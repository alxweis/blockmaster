using UnityEngine;

[CreateAssetMenu]
public class Config : ScriptableObject
{
    [Header("Board:")]
    [Range(0f, 1f)] public float sizeMult;
    public float wideScreenShapeboardYOffset;
    [Range(0f, 1f)] public float tightScreenShapeboardYViewportPos;
    public float maxShapeboardWidth;

    public float rowOffsetToBoardBottom;
    public float shapeToTileSizeMult;
    public float shapeSizeMult;
    public float lerpDuration;
    public float breakingLineDuration;

    [Header("Score:")]
    public int specialMult;
    public int normalMult;
    public float star2SpecialPercentage;
    public float star3SpecialPercentage;

    [Header("Health:")]
    public int maxHealth;
    public float timeForOneHealth;

    [Header("Balancing:")]
    public float scheduledPlayTime;

    [Header("Tile Background Sprite:")]
    public Sprite tileBackground;

    [Header("Block Color:")]
    public Color blockColor;
    public Color _00;
    public Color _01;
    public Color _02;
    public Color _03;
    public Color _04;
    public Color _05;
    public Color _06;
    public Color _07;
    public Color _08;

    [Header("UI Buttons:")]
    public Color highlightButtonColor;
    public Color normalBoosterButtonColor;
    public Color selectedBoosterButtonColor;

    [Header("Theme Color:")]
    public Color defaultThemeColor;

    public Color BlockColor(string name)
    {
        if (name == "00") { return _00; }
        else if (name == "01") { return _01; }
        else if (name == "02") { return _02; }
        else if (name == "03") { return _03; }
        else if (name == "04") { return _04; }
        else if (name == "05") { return _05; }
        else if (name == "06") { return _06; }
        else if (name == "07") { return _07; }
        else if (name == "08") { return _08; }
        return blockColor;
    }
    public Color RandomBlockColor()
    {
        return BlockColor(Random.Range(0, 8).ToString("00"));
    }
}
