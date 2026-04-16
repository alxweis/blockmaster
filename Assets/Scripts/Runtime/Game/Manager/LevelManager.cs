using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : Singleton<LevelManager>
{
    [SerializeField] TextMeshProUGUI levelText, healthText;
    Level level;
    public bool forcedToFail;
    public LevelState state;
    public LevelExit levelExit;
    int moves, revives;
    ShapeDataList shapeDataList;
    bool isBombLevel;
    int bombAmount;
    int usedStartBoosterAmount, usedLevelBoosterAmount;

    void Awake()
    {
        level = GLevel.CurLevel();

        forcedToFail = GTime.IsForcedToFail();
        GLog.LogInfo("ForcedToFail=" + forcedToFail + ", TimeOfSession=" + GTime.GetTimeOfSession().ToString());

        #region Set ShapeDataList
        if (level.shapeMode == ShapeMode.Classic)
        {
            shapeDataList = Resources.Load<ShapeDataList>("ShapeData Lists/00_Classic");
        }
        else if(level.shapeMode == ShapeMode.Advanced)
        {
            shapeDataList = Resources.Load<ShapeDataList>("ShapeData Lists/01_Advanced");
        }
        #endregion

        #region Check if Bomb Level
        isBombLevel = level.groupDict.ContainsKey("bomb");
        #endregion

        levelText.text = level.index.ToString();
        UpdateHealthText();
    }

    public Level Level()
    {
        return level;
    }

    public void SetUsedStartBoosterAmount(int value)
    {
        usedStartBoosterAmount = value;
    }
    public int UsedStartBoosterAmount()
    {
        return usedStartBoosterAmount;
    }

    public void AddUsedLevelBoosterAmount()
    {
        usedLevelBoosterAmount++;
    }
    public int UsedLevelBoosterAmount()
    {
        return usedLevelBoosterAmount;
    }

    public void UpdateHealthText()
    {
        healthText.text = GLive.LiveText() + "<sprite=4>";
    }

    public bool IsShapeBoardInputBlocked()
    {
        return WindowManager.Instance.WindowCount() > 0 || LevelBoosterManager.Instance.GetSelectedBooster() != SelectedLevelBooster.None;
    }

    public void AddMove()
    {
        moves++;
    }
    public void AddRevive()
    {
        revives++;
    }

    public int Moves()
    {
        return moves;
    }
    public int Revives()
    {
        return revives;
    }

    public ShapeDataList GetShapeDataList()
    {
        return shapeDataList;
    }

    public void AddBomb()
    {
        bombAmount++;
    }
    public void RemoveBomb()
    {
        bombAmount--;
    }
    public bool IsBombLevel()
    {
        return isBombLevel;
    }
    public bool CanPlaceBomb(int bombAmountInQueue)
    {
        var gd = GoalManager.Instance.GoalDis("bomb");
        return isBombLevel &&
            !GTutorial.IsActive() &&
            (bombAmountInQueue + bombAmount) < Mathf.Min(3, gd.GetGoalAmount()) &&
            !gd.IsChecked();
    }

    public bool InGameplay()
    {
        return state != LevelState.Over && (Moves() > 0 || UsedLevelBoosterAmount() > 0 || UsedStartBoosterAmount() > 0);
    }

    void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            if (InGameplay())
            {
                GLive.RemoveLive(1);
            }
        }
        else
        {
            if (InGameplay())
            {
                GLive.AddLive(1);
            }
        }
    }
}
