using System;
using UnityEngine;

public static class GLive
{
    public static int Lives()
    {
        return PlayerPrefs.GetInt("health", GConfig.Config().maxHealth);
    }
    public static void AddLive(int amount)
    {
        PlayerPrefs.SetInt("health", Mathf.Min(Lives() + amount, GConfig.Config().maxHealth));
    }
    public static void RemoveLive(int amount)
    {
        PlayerPrefs.SetInt("health", Mathf.Max(Lives() - amount, 0));
    }
    public static void SetNextLiveDatetime(DateTime dateTime)
    {
        Debug.Log(dateTime.ToString());
        PlayerPrefs.SetString("nextLiveDatetime", dateTime.ToString());
    }
    public static DateTime NextLiveDatetime()
    {
        return DateTime.Parse(PlayerPrefs.GetString("nextLiveDatetime", DateTime.Now.AddSeconds(GConfig.Config().timeForOneHealth).ToString()));
    }
    public static string LiveTimerText(this TimeSpan timeSpan)
    {
        if (IsMaxLive() && !InfiniteLives())
        {
            return "FULL";
        }
        if (timeSpan.Days == 0 && timeSpan.Hours == 0)
        {
            return string.Format("{0:00}:{1:00}", timeSpan.Minutes, timeSpan.Seconds);
        }
        return string.Format("{0:0}h {1:0}min", timeSpan.Hours, timeSpan.Minutes);
    }
    public static int TimeInLives(TimeSpan timeSpan)
    {
        return Mathf.FloorToInt((float)timeSpan.TotalSeconds / GConfig.Config().timeForOneHealth);
    }
    public static bool InfiniteLives()
    {
        return PlayerPrefs.GetInt("infiniteHealth", 0) == 1 ? true : false;
    }
    public static void SetInfiniteLives(bool value)
    {
        PlayerPrefs.SetInt("infiniteHealth", value ? 1 : 0);
    }
    public static bool CanPlay()
    {
        if (InfiniteLives())
        {
            return true;
        }
        if (Lives() > 0)
        {
            return true;
        }
        return false;
    }
    public static string LiveText()
    {
        if (InfiniteLives())
        {
            return "\u221E";
        }
        return Lives().ToString();
    }
    public static void EnableInfiniteLive(TimeSpan timeSpan)
    {
        if (InfiniteLives())
        {
            SetNextLiveDatetime(NextLiveDatetime().Add(timeSpan));
        }
        else
        {
            SetInfiniteLives(true);
            SetNextLiveDatetime(DateTime.Now.Add(timeSpan));
        }
    }
    public static float HealthBooster()
    {
        return PlayerPrefs.GetFloat("healthBooster", 1f);
    }
    public static bool IsMaxLive()
    {
        return Lives() == GConfig.Config().maxHealth;
    }
    public static bool CanBuyWithLives(int price)
    {
        if (Lives() >= price)
        {
            return true;
        }
        return false;
    }
}
