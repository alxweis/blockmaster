using System;
using UnityEngine;

public static class GTime
{
    static string ltos = "lasttimeofsession";
    static string to = "timeoffset";
    static string tlqt = "timelastquittime";

    public static void InitTime()
    {
        float offTime = (float)(DateTime.Now - GetLastQuitTime()).TotalSeconds;
        SetTimeOffset(offTime + GetLastTimeOfSession() > TimeRange() ? 0f : offTime + GetLastTimeOfSession());
    }
    public static void TerminateTime()
    {
        SetLastQuitTime();
        SetLastTimeOfSession(GetTimeOfSession());
    }

    public static float GetTimeOfSession()
    {
        return (Time.realtimeSinceStartup + GetTimeOffset()) % TimeRange();
    }
    public static bool IsForcedToFail()
    {
        return GetTimeOfSession() > ScheduledPlayTime();
    }

    static float GetLastTimeOfSession()
    {
        return PlayerPrefs.GetFloat(ltos, 0f);
    }
    static void SetLastTimeOfSession(float time)
    {
        PlayerPrefs.SetFloat(ltos, time % TimeRange());
    }

    static float GetTimeOffset()
    {
        return PlayerPrefs.GetFloat(to, 0f);
    }
    static void SetTimeOffset(float time)
    {
        PlayerPrefs.SetFloat(to, time % TimeRange());
    }

    static DateTime GetLastQuitTime()
    {
        return DateTime.Parse(PlayerPrefs.GetString(tlqt, DateTime.Now.ToString()));
    }
    static void SetLastQuitTime()
    {
        PlayerPrefs.SetString(tlqt, DateTime.Now.ToString());
    }

    static float ScheduledPlayTime()
    {
        return GConfig.Config().scheduledPlayTime;
    }
    static float ScheduledPauseTime()
    {
        return GConfig.Config().timeForOneHealth * 2f;
    }
    static float TimeRange()
    {
        return ScheduledPlayTime() + ScheduledPauseTime();
    }

    public static void Reset()
    {
        PlayerPrefs.DeleteKey(ltos);
        PlayerPrefs.DeleteKey(to);
        PlayerPrefs.DeleteKey(tlqt);
    }
}