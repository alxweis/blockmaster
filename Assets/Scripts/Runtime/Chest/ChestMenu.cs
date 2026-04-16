using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestMenu : Singleton<ChestMenu>
{
    [Header("ChestOpening")]
    [SerializeField] GameObject menu;
    Animator anim;
    [SerializeField] Image chestIcon;
    [SerializeField] Image rewardIcon;
    [SerializeField] TextMeshProUGUI rewardAmountText;
    [SerializeField] TextMeshProUGUI chestRewardCountText;
    [SerializeField] ParticleSystem rocketParticles, smokeParticles, glitterParticles;
    [SerializeField] Transform rewardParticles;
    [SerializeField] Transform chestLight;

    int currentRewardIndex;
    float rocketDur = 0.15f;
    bool emitRocketLeft, emitting;
    ChestType type;
    Reward[] rewards;

    void Start()
    {
        anim = menu.GetComponent<Animator>();
    }

    public void EnableChestOpening(ChestType type, Reward[] rewards)
    {
        this.type = type;
        this.rewards = rewards;
        currentRewardIndex = 0;
        emitRocketLeft = Random.value > 0.5f;
        EmitCurrentReward();
    }

    void DisableChestOpening()
    {
        type = ChestType.None;
        currentRewardIndex = 0;
        emitRocketLeft = false;
        chestLight.gameObject.SetActive(false);
        rewardIcon.gameObject.SetActive(false);
        AudioManager.Instance.StopSound("glitter");
        StopCoroutine(CChestLight());

        StartCoroutine(CVisualPayout());

        rewards = null;
        menu.SetActive(false);
    }

    IEnumerator CVisualPayout()
    {
        foreach (Reward reward in rewards)
        {
            GameManager.Instance.AddReward(reward, Vector2.zero);
            yield return new WaitForSeconds(0.3f);
        }
    }

    void EmitCurrentReward()
    {
        StartCoroutine(CEmitCurrentReward(type, rewards));
    }
    IEnumerator CEmitCurrentReward(ChestType type, Reward[] rewards)
    {
        yield return new WaitForEndOfFrame();
        emitting = true;
        //InputManager.Instance.Lock();

        if (currentRewardIndex == 0)
        {
            UpdateRewardText();
            menu.SetActive(true);
            chestIcon.sprite = GChest.Chest(type).iconClosed;
            anim.SetTrigger("Open");
            yield return new WaitForSeconds(0.15f);
            AudioManager.Instance.PlaySound("impact");
            yield return new WaitForSeconds(0.3f);
        }

        anim.SetTrigger("Emit");

        if (currentRewardIndex == 0)
        {
            AudioManager.Instance.PlaySound("chestopen");
        }
        else
        {
            AudioManager.Instance.PlaySound("chestnextreward");
        }

        yield return new WaitForSeconds(0.1f / anim.speed);

        if(currentRewardIndex == 0)
        {
            chestIcon.sprite = GChest.Chest(type).iconOpen;
            StartCoroutine(CChestLight());
        }

        yield return new WaitForSeconds(0.1f / anim.speed);

        if(currentRewardIndex == 0)
        {
            glitterParticles.Play();
            AudioManager.Instance.PlaySound("glitter", true);
        }

        smokeParticles.Play();
        StartCoroutine(CEmitRocket(rocketDur / anim.speed));

        Reward reward = rewards[currentRewardIndex];
        rewardIcon.sprite = reward.Icon();
        rewardAmountText.text = reward.Text();
        
        currentRewardIndex++;
        UpdateRewardText();

        yield return new WaitForSeconds((rocketDur + 0.1f) / anim.speed);

        //InputManager.Instance.Unlock();
        anim.speed = 1f;
        emitting = false;

        StartCoroutine(EInputDisableDelay());
    }

    IEnumerator EInputDisableDelay()
    {
        InputManager.Instance.Lock();
        yield return new WaitForSeconds(0.2f);
        InputManager.Instance.Unlock();
    }

    IEnumerator CEmitRocket(float dur)
    {
        rocketParticles.Play();
        float t = 0f;
        Vector3 startPos = rocketParticles.transform.localPosition;
        Vector3 endPos = startPos;
        startPos.y = -200f;
        endPos.y = 350f;
        float offset = emitRocketLeft ? Random.Range(-200f, -100f) : Random.Range(100f, 200f);

        while (t < dur)
        {
            t += Time.deltaTime;
            rocketParticles.transform.localPosition = GGenerics.BezierCurve(startPos, endPos, offset, t / dur);
            yield return null;
        }
        rocketParticles.transform.localPosition = endPos;
        emitRocketLeft = !emitRocketLeft;
        PlayRewardParticles();
    }

    public void OnNextReward()
    {
        if (emitting)
        {
            // Skip to Reward Presentation
            anim.speed = 3f;
        }
        else
        {
            // Next Reward
            if (currentRewardIndex < rewards.Length)
            {
                EmitCurrentReward();
            }
            else
            {
                DisableChestOpening();
            }
        }
    }

    void PlayRewardParticles()
    {
        foreach (ParticleSystem ps in rewardParticles.GetComponentsInChildren<ParticleSystem>())
        {
            ps.Play();
        }
    }
    void UpdateRewardText()
    {
        chestRewardCountText.text = currentRewardIndex == rewards.Length ? "Tap to close!" : (rewards.Length - currentRewardIndex).ToString() + " more rewards!";
    }

    IEnumerator CChestLight()
    {
        chestLight.gameObject.SetActive(true);
        chestLight.localEulerAngles = Vector3.forward * Random.Range(0f, 360f); 
        float t = 0f;
        float dur = 3f;
        float normal = 0.8f;
        float expand = 1f;
        bool expandMode = true;

        while (chestLight.gameObject.activeSelf)
        {
            while (t < dur)
            {
                t += Time.deltaTime;
                chestLight.RotateAround(chestLight.position, transform.forward, Time.deltaTime * 5f);
                float nt = GGenerics.SmootherStep(t / dur);
                float scale = expandMode ? Mathf.Lerp(normal, expand, nt) : Mathf.Lerp(expand, normal, nt);
                chestLight.localScale = Vector2.one * scale;
                yield return null;
            }
            t = 0f;
            chestLight.localScale = Vector2.one * (expandMode ? expand : normal);
            expandMode = !expandMode;
            yield return null;
        }
    }
}
