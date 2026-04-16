using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class GBooster
{
    // Home -> Level
    public static bool isBonbon { set; get; }
    public static bool isCracker { set; get; }
    public static bool isCookie { set; get; }

    public static void SetBoosterText(TextMeshProUGUI text, int amount)
    {
        text.text = amount > 0 ? amount.ToString() : "+";
    }

    #region Start Booster
    public static void SetStartBooster(params bool[] vs)
    {
        isBonbon = vs[0];
        isCracker = vs[1];
        isCookie = vs[2];
    }
    public static List<bool> StartBooster()
    {
        List<bool> vs = new List<bool>();
        vs.Add(isBonbon);
        vs.Add(isCracker);
        vs.Add(isCookie);

        return vs;
    }

    public static void AddBonbon(int amount = 1)
    {
        PlayerPrefs.SetInt("bonbon", Bonbon() + amount);
    }
    public static void RemoveBonbon(int amount = 1)
    {
        PlayerPrefs.SetInt("bonbon", Mathf.Max(Bonbon() - amount, 0));
    }
    public static int Bonbon()
    {
        return PlayerPrefs.GetInt("bonbon", 1);
    }

    public static void AddCracker(int amount = 1)
    {
        PlayerPrefs.SetInt("cracker", Cracker() + amount);
    }
    public static void RemoveCracker(int amount = 1)
    {
        PlayerPrefs.SetInt("cracker", Mathf.Max(Cracker() - amount, 0));
    }
    public static int Cracker()
    {
        return PlayerPrefs.GetInt("cracker", 1);
    }

    public static void AddCookie(int amount = 1)
    {
        PlayerPrefs.SetInt("cookie", Cookie() + amount);
    }
    public static void RemoveCookie(int amount = 1)
    {
        PlayerPrefs.SetInt("cookie", Mathf.Max(Cookie() - amount, 0));
    }
    public static int Cookie()
    {
        return PlayerPrefs.GetInt("cookie", 1);
    }
    #endregion

    #region Level Booster
    public static void AddHammer(int amount = 1)
    {
        PlayerPrefs.SetInt("hammer", Hammer() + amount);
    }
    public static void RemoveHammer(int amount = 1)
    {
        PlayerPrefs.SetInt("hammer", Mathf.Max(Hammer() - amount, 0));
    }
    public static int Hammer()
    {
        return PlayerPrefs.GetInt("hammer", 0);
    }

    public static void AddFlash(int amount = 1)
    {
        PlayerPrefs.SetInt("flash", Flash() + amount);
    }
    public static void RemoveFlash(int amount = 1)
    {
        PlayerPrefs.SetInt("flash", Mathf.Max(Flash() - amount, 0));
    }
    public static int Flash()
    {
        return PlayerPrefs.GetInt("flash", 0);
    }

    public static void AddRocket(int amount = 1)
    {
        PlayerPrefs.SetInt("rocket", Rocket() + amount);
    }
    public static void RemoveRocket(int amount = 1)
    {
        PlayerPrefs.SetInt("rocket", Mathf.Max(Rocket() - amount, 0));
    }
    public static int Rocket()
    {
        return PlayerPrefs.GetInt("rocket", 0);
    }

    public static void AddDice(int amount = 1)
    {
        PlayerPrefs.SetInt("dice", Dice() + amount);
    }
    public static void RemoveDice(int amount = 1)
    {
        PlayerPrefs.SetInt("dice", Mathf.Max(Dice() - amount, 0));
    }
    public static int Dice()
    {
        return PlayerPrefs.GetInt("dice", 0);
    }
    #endregion
}

public enum SelectedStartBooster
{
    None,
    Bonbon,
    Cracker,
    Cookie
}

public enum SelectedLevelBooster
{
    None,
    Flash,
    Rocket,
    Dice,
    Hammer
}