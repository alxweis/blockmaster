using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinWheel : MonoBehaviour
{
    [SerializeField] Button freeSpinButton;
    [SerializeField] Button paySpinButton;
    [SerializeField] GameObject payButtonContainer, freeButtonContainer;
    [SerializeField] TextMeshProUGUI freeSpinText;
    [SerializeField] float duration;
    [SerializeField] float turnAmount;
    [SerializeField] Transform wheel, wheelContainer;
    [SerializeField] List<CoinField> coinFields;
    List<CoinField> absFields;
    bool payMode;
    TimeSpan timer;
    int testReference;

    void Awake()
    {
        if (GGenerics.IsWideScreen())
        {
            wheelContainer.localScale = Vector2.one * 0.75f;
        }

        testReference = coinFields[0].reward;
        absFields = new List<CoinField>();
        foreach (var cf in coinFields)
        {
            for (int i = 0; i < cf.absProbability; i++)
            {
                absFields.Add(cf);
            }
        }
    }

    void OnEnable()
    {
        TimeSpan offTime = TimeSpan.FromSeconds((DateTime.Now - GCoinWheel.GetLastQuitTime()).TotalSeconds);

        bool lastPayMode = GCoinWheel.GetLastTimer() < GCoinWheel.TotalTime();
        if (lastPayMode)
        {
            TimeSpan delta = GCoinWheel.GetLastTimer() - offTime;
            bool currentPayMode = delta > TimeSpan.Zero;
            if (currentPayMode) timer = delta;
            SetPayMode(currentPayMode);
        }
        else
        {
            SetPayMode(false);
        }
    }

    void SetPayMode(bool value)
    {
        if (value)
        {
            // PayMode will be enabled
            InvokeRepeating("StartTimer", 0f, 1f);
            freeButtonContainer.gameObject.SetActive(false);
            payButtonContainer.gameObject.SetActive(true);
            wheel.GetComponent<Image>().sprite = Resources.Load<Sprite>("Art/CoinWheel/GoldWheel");

            if (coinFields[0].reward == testReference)
            {
                foreach (CoinField cf in coinFields)
                {
                    cf.reward *= 10;
                }
            }
        }
        else
        {
            // PayMode will be disabled
            CancelInvoke("StartTimer");
            timer = GCoinWheel.TotalTime();
            payButtonContainer.gameObject.SetActive(false);
            freeButtonContainer.gameObject.SetActive(true);
            wheel.GetComponent<Image>().sprite = Resources.Load<Sprite>("Art/CoinWheel/CoinWheel");

            if (coinFields[0].reward == testReference * 10)
            {
                foreach (CoinField cf in coinFields)
                {
                    cf.reward /= 10;
                }
            }
        }
        payMode = value;
        UpdateWheel();
    }

    void UpdateWheel()
    {
        wheel.GetChild(0).gameObject.SetActive(!payMode);
        wheel.GetChild(1).gameObject.SetActive(payMode);

        Transform container = payMode ? wheel.GetChild(1) : wheel.GetChild(0);

        for (int i = 0; i < container.childCount; i++)
        {
            container.GetChild(i).GetComponent<TextMeshProUGUI>().text = coinFields[i].reward.ToShortNString();
        }
    }

    void StartTimer()
    {
        timer -= TimeSpan.FromSeconds(1);
        if (timer < TimeSpan.Zero) timer = TimeSpan.Zero;
        freeSpinText.text = "Free spin in " + string.Format("{0:00}:{1:00}:{2:00}", timer.Hours, timer.Minutes, timer.Seconds);

        if(timer <= TimeSpan.Zero && payMode)
        {
            StartCoroutine(SwitchPayMode(false));
        }
    }

    IEnumerator SwitchPayMode(bool value)
    {
        InputManager.Instance.Lock();
        yield return new WaitUntil(() => InputManager.Instance.NoActionsRun());
        InputManager.Instance.Unlock();
        SetPayMode(value);
    }

    void OnDisable()
    {
        CancelInvoke("StartTimer");
        GCoinWheel.SetLastTimer(timer);
        GCoinWheel.SetLastQuitTime(DateTime.Now);
    }

    public void OnSpin()
    {
        StartCoroutine(ESpinWheel());
    }

    IEnumerator ESpinWheel()
    {
        InputManager.Instance.AddRunningAction();
        InputManager.Instance.Lock();
        AudioManager.Instance.PlaySound("luckywheelspin");
        CurrentButton().interactable = false;

        CoinField targetField = absFields[UnityEngine.Random.Range(0, absFields.Count)];
        float targetAngle = RandomAngleOnField(targetField);

        float t = 0f;
        int lastTurnCounter = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            float dt = t / duration;
            float angle = Mathf.Lerp(0f, turnAmount * 360f + targetAngle, 1f - ((1f - dt) * (1f - dt) * (1f - dt)));
            wheel.eulerAngles = Vector3.forward * angle;

            float maxTicks = turnAmount * 8f;
            int tickCounter = (int)Mathf.Lerp(0, maxTicks, 1f - ((1f - dt) * (1f - dt) * (1f - dt)));
            float tickAngle = 45f * tickCounter + 22.5f;
            if (dt > 0.5f && angle >= tickAngle && lastTurnCounter < tickCounter && tickCounter < maxTicks)
            {
                lastTurnCounter = tickCounter;
                AudioManager.Instance.PlaySound("luckywheeltick");
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.15f);
        AudioManager.Instance.PlaySound("luckywheelreward");

        t = 0f;
        float dur = 0.2f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float angle = Mathf.Lerp(targetAngle, MidAngleOnField(targetField), GGenerics.SmootherStep(t / dur));
            wheel.eulerAngles = Vector3.forward * angle;
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);
        AudioManager.Instance.PlaySound("collect");
        GameManager.Instance.AddCoins(targetField.reward, CurrentButton().transform.position);

        CurrentButton().interactable = true;

        if (!payMode)
        {
            StartCoroutine(SwitchPayMode(true));
        }
        else
        {
            InputManager.Instance.Unlock();
        }

        InputManager.Instance.RemoveRunningAction();
    }

    float RandomAngleOnField(CoinField cf)
    {
        float offset = 45f * 0.5f;
        int i = coinFields.IndexOf(cf);
        return UnityEngine.Random.Range((float)i, i + 1) * 45f - offset;
    }
    float MidAngleOnField(CoinField cf)
    {
        float offset = 45f * 0.5f;
        int i = coinFields.IndexOf(cf);
        return (i + 0.5f) * 45f - offset;
    }

    Button CurrentButton()
    {
        return payMode ? paySpinButton : freeSpinButton;
    }
}

public static class GCoinWheel
{
    public static void SetLastQuitTime(DateTime dateTime)
    {
        PlayerPrefs.SetString("coinwheelquittime", dateTime.ToString());
    }
    public static DateTime GetLastQuitTime()
    {
        return DateTime.Parse(PlayerPrefs.GetString("coinwheelquittime", DateTime.Now.ToString()));
    }

    public static void SetLastTimer(TimeSpan ts)
    {
        PlayerPrefs.SetString("coinwheeltimer", ts.ToString());
    }
    public static TimeSpan GetLastTimer()
    {
        return TimeSpan.Parse(PlayerPrefs.GetString("coinwheeltimer", TotalTime().ToString()));
    }

    public static TimeSpan TotalTime()
    {
        return TimeSpan.FromHours(24);
    }
}

[Serializable]
public class CoinField
{
    public string id;
    public int reward;
    public int absProbability;
}