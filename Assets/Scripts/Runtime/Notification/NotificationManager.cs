using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Notifications.Android;

public class NotificationManager : Singleton<NotificationManager>
{
    List<int> remindersIds = new List<int>();

    void Awake()
    {
        AndroidNotificationCenter.CancelAllNotifications();

        CreateChannel("reminders", "Reminders", "General Reminders");

        if (AndroidNotificationCenter.UserPermissionToPost != PermissionStatus.Allowed)
        {
            StartCoroutine(RequestNotificationPermission());
        }
    }

    void CreateChannel(string id, string name, string description)
    {
        AndroidNotificationChannel channel = new AndroidNotificationChannel()
        {
            Id = id,
            Name = name,
            Importance = Importance.High,
            EnableLights = true,
            EnableVibration = true,
            LockScreenVisibility = LockScreenVisibility.Public,
            Description = description
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }

    IEnumerator RequestNotificationPermission()
    {
        var request = new PermissionRequest();
        while (request.Status == PermissionStatus.RequestPending)
        {
            yield return null;
        }

        // here use request.Status to determine users response
    }

    public int SendNotification(string channelId, string title, string text, TimeSpan delay)
    {
        if (channelId == null || channelId == "" || title == null || title == "" || text == null || text == "" || delay < TimeSpan.Zero) return 0;

        AndroidNotification notification = new AndroidNotification()
        {
            Title = title,
            Text = text,
            SmallIcon = "icon_0",
            LargeIcon = "icon_1",
            ShowTimestamp = true,
            FireTime = DateTime.Now.Add(delay)
        };

        int id = AndroidNotificationCenter.SendNotification(notification, channelId);

        if (AndroidNotificationCenter.CheckScheduledNotificationStatus(id) == NotificationStatus.Scheduled)
        {
            AndroidNotificationCenter.CancelScheduledNotification(id);
            AndroidNotificationCenter.SendNotification(notification, channelId);
        }
        return id;
    }
    public void SendNotification(string channelId, string title, string text, TimeSpan delay, int id)
    {
        if (channelId == null || channelId == "" || title == null || title == "" || text == null || text == "" || delay < TimeSpan.Zero) return;

        AndroidNotification notification = new AndroidNotification()
        {
            Title = title,
            Text = text,
            SmallIcon = "icon_0",
            LargeIcon = "icon_1",
            ShowTimestamp = true,
            FireTime = DateTime.Now.Add(delay)
        };
        
        AndroidNotificationCenter.SendNotificationWithExplicitID(notification, channelId, id);

        if (AndroidNotificationCenter.CheckScheduledNotificationStatus(id) == NotificationStatus.Scheduled)
        {
            AndroidNotificationCenter.CancelScheduledNotification(id);
            AndroidNotificationCenter.SendNotification(notification, channelId);
        }
    }

    void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            string channelId = "reminders";
            remindersIds.Add(SendNotification(channelId, "Time to play a level!🌟", "New levels waiting for you!", TimeSpan.FromDays(5)));
            remindersIds.Add(SendNotification(channelId, "We miss you💔", "New levels waiting for you!", TimeSpan.FromDays(10)));

            if (!GLive.InfiniteLives() && !GLive.IsMaxLive())
            {
                TimeSpan delay = GLive.NextLiveDatetime() - DateTime.Now + (GConfig.Config().maxHealth - GLive.Lives() - 1) * TimeSpan.FromSeconds(GConfig.Config().timeForOneHealth);
                if (delay.TotalSeconds > GConfig.Config().timeForOneHealth)
                {
                    remindersIds.Add(SendNotification(channelId, "Your lives have been refilled " + GConfig.Config().maxHealth.ToString() + "x❤️", "Come back and play a level!", delay));
                }
            }

            TimeSpan dailyRewardDelay = GCalendar.TimeToDailyReward();
            if(dailyRewardDelay > TimeSpan.Zero)
            {
                remindersIds.Add(SendNotification(channelId, "Your daily reward is waiting for you!🎁", "Claim your daily reward now!", dailyRewardDelay));
            }

            if (GCalendar.GetStreak() > 0)
            {
                TimeSpan streakDelay = DateTime.Now.AddDays(1).Date.AddHours(12) - DateTime.Now; // Time until tomorrow 12 am
                remindersIds.Add(SendNotification(channelId, "Return quickly, or risk losing your streak!🔥", "Come back and play a level!", streakDelay));
            }
        }
        else
        {
            foreach (int id in remindersIds)
            {
                AndroidNotificationCenter.CancelNotification(id);
            }
        }
    }
}
