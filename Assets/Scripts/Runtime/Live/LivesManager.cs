using System;
using TMPro;
using UnityEngine;

public class LivesManager : Singleton<LivesManager>
{
    public LiveCurrencyDisplay liveDisplay;
    public TextMeshProUGUI timerText;
    TimeSpan timer;

    void Awake()
    {
        Init();
        StartTimer();
    }

    void Init()
    {
        liveDisplay.UpdateDisplay();
        timer = GLive.NextLiveDatetime() - DateTime.Now;
        Debug.Log(GLive.NextLiveDatetime().ToString());
    }

    public void FreezeTimer()
    {
        CancelInvoke("Timer");
    }
    public void UnfreezeTimer()
    {
        StartTimer();
    }

    void Timer()
    {
        if (!GLive.InfiniteLives() && GLive.IsMaxLive())
        {
            ResetTimer();
            return;
        }

        if (timer > TimeSpan.Zero) timer = GLive.NextLiveDatetime() - DateTime.Now;

        if (timer <= TimeSpan.Zero)
        {
            if (GLive.InfiniteLives())
            {
                GLive.SetInfiniteLives(false);
                GLive.AddLive(GConfig.Config().maxHealth);
                liveDisplay.UpdateDisplay();
                ResetTimer();
            }
            else
            {
                int livesAmount = (int)(timer.Duration().TotalSeconds / GConfig.Config().timeForOneHealth) + 1;
                AddLive(livesAmount);

                if (GLive.IsMaxLive())
                {
                    timer = TimeSpan.FromSeconds(GConfig.Config().timeForOneHealth);
                }
                else
                {
                    timer = TimeSpan.FromSeconds(Mod((int)timer.TotalSeconds, (int)GConfig.Config().timeForOneHealth));
                }
            }
        }
     
        timerText.text = GLive.LiveTimerText(timer);
    }

    int Mod(int a, int n)
    {
        return (a % n + n) % n;
    }

    void StartTimer()
    {
        InvokeRepeating("Timer", 0f, 1f / GLive.HealthBooster());
    }
    void ResetTimer()
    {
        GLive.SetNextLiveDatetime(DateTime.Now.AddSeconds(GConfig.Config().timeForOneHealth));
        timer = TimeSpan.FromSeconds(GConfig.Config().timeForOneHealth);
        timerText.text = GLive.LiveTimerText(timer);
    }

    public void AddLive(int amount)
    {
        if (GLive.InfiniteLives())
        {
            return;
        }

        GLive.AddLive(amount);
        timerText.text = GLive.LiveTimerText(timer);
        liveDisplay.UpdateDisplay();

        if (GLive.IsMaxLive())
        {
            ResetTimer();
        }
    }
    public void RemoveLive(int amount)
    {
        if (GLive.InfiniteLives())
        {
            return;
        }

        GLive.RemoveLive(amount);
        timerText.text = GLive.LiveTimerText(timer);
        liveDisplay.UpdateDisplay();
    }

    public void EnableInfiniteLives(TimeSpan timeSpan)
    {
        if (GLive.InfiniteLives())
        {
            timer = timer.Add(timeSpan);
        }
        else
        {
            GLive.SetInfiniteLives(true);
            timer = timeSpan;
        }

        timerText.text = GLive.LiveTimerText(timer);
        liveDisplay.UpdateDisplay();
    }

    public TimeSpan GetTimer()
    {
        return timer;
    }

    //void OnDisable()
    //{
    //    GLive.SetNextLiveDatetime(DateTime.Now.Add(timer));
    //}

    //void OnApplicationFocus(bool focus)
    //{
    //    if (!focus)
    //    {
    //        OnDisable();
    //    }
    //    else
    //    {
    //        Init();
    //    }
    //}
}
