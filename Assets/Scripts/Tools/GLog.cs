using UnityEngine;

public static class GLog
{
    public static string LogSucces(string text, bool show = true)
    {
        string logText = "<color=#" + ColorUtility.ToHtmlStringRGBA(new Color(0.5f, 1f, 0.5f)) + ">SUCCESS: </color>" + text;
        if (show) Debug.Log(logText);
        return logText;
    }

    public static string LogWarning(string text, bool show = true)
    {
        string logText = "<color=#" + ColorUtility.ToHtmlStringRGBA(new Color(1f, 1f, 0.5f)) + ">WARNING: </color>" + text;
        if (show) Debug.Log(logText);
        return logText;
    }

    public static string LogError(string text, bool show = true)
    {
        string logText = "<color=#" + ColorUtility.ToHtmlStringRGBA(new Color(1f, 0.5f, 0.5f)) + ">ERROR: </color>" + text;
        if (show) Debug.Log(logText);
        return logText;
    }

    public static string LogInfo(string text, bool show = true)
    {
        string logText = "<color=#" + ColorUtility.ToHtmlStringRGBA(new Color(0.5f, 0.5f, 1f)) + ">INFO: </color>" + text;
        if (show) Debug.Log(logText);
        return logText;
    }
}
