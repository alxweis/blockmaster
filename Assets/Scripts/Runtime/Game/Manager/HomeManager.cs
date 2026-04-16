using System;
using System.Collections;
using UnityEngine;

public class HomeManager : Singleton<HomeManager>
{
    void Start()
    {
        StartCoroutine(ISetUp());
    }

    IEnumerator ISetUp()
    {
        yield return new WaitForEndOfFrame();

        #region Calendar
        // Streak
        var nextDateOfLastPlayTime = GCalendar.GetLastQuitTime().AddDays(1).Date;
        if (nextDateOfLastPlayTime == DateTime.Now.Date)
        {
            GCalendar.IncreaseStreak();
            // Streak Notify
            var calendar_nm = Navi.Instance.Find("calendar").GetNotifyMark();
            if (!calendar_nm.HasReason(NotifyReason.ClickHere)) calendar_nm.Add(NotifyReason.ClickHere);
            WindowManager.Instance.Activate("StreakIncrease");
        }
        else if (nextDateOfLastPlayTime < DateTime.Now.Date)
        {
            GCalendar.ResetStreak();
            WindowManager.Instance.Activate("StreakReset");
        }

        // DailyReward Notify
        if (GCalendar.TimeToDailyReward() == TimeSpan.Zero)
        {
            var calendar_nm = Navi.Instance.Find("calendar").GetNotifyMark();
            if (!calendar_nm.HasReason(NotifyReason.OpenChest)) calendar_nm.Add(NotifyReason.OpenChest);
        }
        #endregion

        #region Coin Wheel Notify
        bool payMode = false;
        TimeSpan offTime = TimeSpan.FromSeconds((DateTime.Now - GCoinWheel.GetLastQuitTime()).TotalSeconds);

        bool lastPayMode = GCoinWheel.GetLastTimer() < GCoinWheel.TotalTime();
        if (lastPayMode)
        {
            TimeSpan delta = GCoinWheel.GetLastTimer() - offTime;
            payMode = delta > TimeSpan.Zero;
        }

        var nm = Navi.Instance.Find("coinwheel").GetNotifyMark();
        if (!payMode && !nm.HasReason(NotifyReason.ClickHere)) nm.Add(NotifyReason.ClickHere);
        #endregion

        bool startNextLevel = GReward.GetChestReward() == ChestType.None && StarChestRewardButton.Instance.StarsToClaimForReward() > GReward.GetStarReward();
        GReward.PayoutPendingLevelReward();
        yield return new WaitUntil(() => InputManager.Instance.NoActionsRun());

        if (GLevel.IsLevelUp())
        {
            LevelUp(startNextLevel);
        }
    }

    public void LevelUp(bool startNextLevel)
    {
        PlayButton.Instance.LevelUp(startNextLevel);
        GLevel.SetIsLevelUp(false);
    }
}
