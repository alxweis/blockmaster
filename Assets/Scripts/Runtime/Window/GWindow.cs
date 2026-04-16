using UnityEngine;

public static class GWindow
{
    public static WindowList WindowList()
    {
        return Resources.Load<WindowList>("Window List");
    }
}

[System.Serializable]
public struct WindowData
{
    public string name;
    public Window prefab;
    public Scene exlusiveScene;
}

public enum WindowIntention
{
    None,
    StartLevel,
    StartBooster,
    LevelBooster,
    Revive,
    RestartLevel
}