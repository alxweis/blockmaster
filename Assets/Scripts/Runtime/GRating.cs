using UnityEngine;

public static class GRating
{
    static int firstLevelToRate = 5;
    static int levelDistanceToNextRate = 15;

    public static bool CanRate()
    {
        if (HasRated() || Application.internetReachability == NetworkReachability.NotReachable) return false;
        return GetRateCounter() <= 1;
    }

    public static void ShowEnjoy()
    {
        WindowManager.Instance.Activate("Enjoy");
        ResetRateCounter();
    }

    static int GetRateCounter()
    {
        return PlayerPrefs.GetInt("ratecounter", firstLevelToRate - 1);
    }
    static void SetRateCounter(int value)
    {
        PlayerPrefs.SetInt("ratecounter", Mathf.Max(0, value));
    }

    public static void DecreaseRateCounter()
    {
        SetRateCounter(GetRateCounter() - 1);
    }
    static void ResetRateCounter()
    {
        SetRateCounter(levelDistanceToNextRate);
    }

    public static void FinishedRating()
    {
        PlayerPrefs.SetInt("rated", 1);
    }
    public static bool HasRated()
    {
        return PlayerPrefs.HasKey("rated");
    }
}