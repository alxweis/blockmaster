using UnityEngine;

public static class GSettings
{
    public static bool GetMusic()
    {
        return PlayerPrefs.GetInt("music", 1) == 1 ? true : false;
    }
    public static void SetMusic(bool value)
    {
        PlayerPrefs.SetInt("music", value ? 1 : 0);
    }
    public static bool GetSound()
    {
        return PlayerPrefs.GetInt("sound", 1) == 1 ? true : false;
    }
    public static void SetSound(bool value)
    {
        PlayerPrefs.SetInt("sound", value ? 1 : 0);
    }
}
