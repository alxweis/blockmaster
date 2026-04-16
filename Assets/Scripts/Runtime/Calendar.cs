using Coffee.UIEffects;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Calendar : Window
{
    [SerializeField] TextMeshProUGUI streakText, dRButtonText;
    [SerializeField] Button dRButton;
    [SerializeField] Image dRIcon;
    [SerializeField] GameObject streakOffIcon, streakOnIcon;
    TimeSpan dRTimer;

    void OnEnable()
    {
        Navi.Instance.Find("calendar").GetNotifyMark().Remove(NotifyReason.ClickHere);

        #region DailyReward
        TimeSpan delta = GCalendar.TimeToDailyReward();
        if (delta == TimeSpan.Zero)
        {
            ActivateDailyReward();
        }
        else
        {
            DeactivateDailyReward(delta);
        }
        #endregion

        #region Streak
        streakText.text = GCalendar.StreakText();
        if(GCalendar.GetStreak() > 0)
        {
            ActivateStreakEffects();
        }
        else
        {
            DeactivateStreakEffects();
        }
        #endregion
    }

    void ActivateDailyReward()
    {
        if(IsInvoking("StartTimer")) CancelInvoke("StartTimer");
        dRTimer = TimeSpan.Zero;

        dRButtonText.text = "Open now!";
        dRButton.interactable = true;
        dRButton.GetComponent<UIShiny>().enabled = true;
        dRIcon.GetComponent<UIEffect>().enabled = false;
    }
    void DeactivateDailyReward(TimeSpan startTime)
    {
        dRTimer = startTime;
        InvokeRepeating("StartTimer", 0f, 1f);

        dRButtonText.text = "Come back in ...";
        dRButton.interactable = false;
        dRButton.GetComponent<UIShiny>().enabled = false;
        dRIcon.GetComponent<UIEffect>().enabled = true;
    }

    void ActivateStreakEffects()
    {
        streakOffIcon.SetActive(false);
        streakOnIcon.SetActive(true);
    }
    void DeactivateStreakEffects()
    {
        streakOffIcon.SetActive(true);
        streakOnIcon.SetActive(false);
    }

    void StartTimer()
    {
        dRTimer -= TimeSpan.FromSeconds(1);
        if (dRTimer < TimeSpan.Zero) dRTimer = TimeSpan.Zero;
        dRButtonText.text = "Come back in " + string.Format("{0:00}:{1:00}:{2:00}", dRTimer.Hours, dRTimer.Minutes, dRTimer.Seconds);

        if (dRTimer <= TimeSpan.Zero)
        {
            ActivateDailyReward();
        }
    }

    public void OpenDailyReward()
    {
        Navi.Instance.Find("calendar").GetNotifyMark().Remove(NotifyReason.OpenChest);
        var type = ChestType.Small;
        var rewards = GChest.GetRandomRewards(type);

        foreach (Reward reward in rewards)
        {
            reward.Payout();
        }

        ChestMenu.Instance.EnableChestOpening(type, rewards);
        DeactivateDailyReward(GCalendar.TotalDailyRewardTime());
        Deactivate();
    }

    void OnDisable()
    {
        if(IsInvoking("StartTimer")) CancelInvoke("StartTimer");
        GCalendar.SetLastDailyRewardTimer(dRTimer);
        GCalendar.SetLastQuitTime(DateTime.Now);
    }
}

public static class GCalendar
{
    public static int GetStreak()
    {
        return PlayerPrefs.GetInt("streak", 0);
    }
    public static void IncreaseStreak()
    {
        PlayerPrefs.SetInt("streak", GetStreak() + 1);
    }
    public static void ResetStreak()
    {
        PlayerPrefs.SetInt("streak", 0);
    }
    public static string StreakText()
    {
        return GetStreak().ToString() + " day" + (GetStreak() == 1 ? "" : "s");
    }

    public static void SetLastQuitTime(DateTime dateTime)
    {
        PlayerPrefs.SetString("streakquittime", dateTime.ToString());
    }
    public static DateTime GetLastQuitTime()
    {
        return DateTime.Parse(PlayerPrefs.GetString("streakquittime", DateTime.Now.ToString()));
    }

    public static void SetLastDailyRewardTimer(TimeSpan ts)
    {
        PlayerPrefs.SetString("dailyrewardtimer", ts.ToString());
    }
    public static TimeSpan GetLastDailyRewardTimer()
    {
        return TimeSpan.Parse(PlayerPrefs.GetString("dailyrewardtimer", TotalDailyRewardTime().ToString()));
    }
    public static TimeSpan TotalDailyRewardTime()
    {
        return TimeSpan.FromHours(12);
    }
    public static TimeSpan TimeToDailyReward()
    {
        TimeSpan offTime = TimeSpan.FromSeconds((DateTime.Now - GetLastQuitTime()).TotalSeconds);
        TimeSpan delta = GetLastDailyRewardTimer() - offTime;
        if(delta < TimeSpan.Zero)
        {
            return TimeSpan.Zero;
        }
        return delta;
    }
}