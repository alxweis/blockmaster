using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GTutorial
{
    public static bool IsActive()
    {
        return PlayerPrefs.GetInt("istutorial", 1) == 1 ? true : false;
    }
    public static void Disable()
    {
        PlayerPrefs.SetInt("istutorial", 0);
    }

    public static int GetId()
    {
        return PlayerPrefs.GetInt("tutorialid", 0);
    }
    public static void IncreaseId()
    {
        PlayerPrefs.SetInt("tutorialid", GetId() + 1);
    }

    public static List<string> GetKnownGoalsList()
    {
        return PlayerPrefs.GetString("knowngoals", DefaultKnownGoals()).Split(", ").ToList();
    }
    public static string GetKnownGoals()
    {
        return PlayerPrefs.GetString("knowngoals", DefaultKnownGoals());
    }
    public static void AddToKnownGoals(string goalName)
    {
        if (GetKnownGoalsList().Contains(goalName)) return;
        PlayerPrefs.SetString("knowngoals", GetKnownGoals() + ", " + goalName);
    }
    static string DefaultKnownGoals()
    {
        return "match, woodbox";
    }
}
