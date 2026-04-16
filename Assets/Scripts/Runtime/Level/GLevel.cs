using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GLevel
{
    public static Level Level(int index)
    {
        return LevelList().levels.Find(l => l.index == index);
    }
    public static Level CurLevel()
    {
        return LevelList().levels.Find(l => l.index == LevelIndex());
    }
    public static LevelData LevelData(int index)
    {
        return LevelDataList().levelDatas.Find(d => d.index == index);
    }
    public static void SaveLevel(int index, int bestScore, float bestProgress)
    {
        LevelData ld = new LevelData(index, bestScore, bestProgress);

        LevelData existing = LevelDataList().levelDatas.Find(o => o.index == ld.index);
        if (existing != null)
        {
            if (ld.bestScore <= existing.bestScore)
            {
                ld.bestScore = existing.bestScore;
            }
            if (ld.bestProgress <= existing.bestProgress)
            {
                ld.bestProgress = existing.bestProgress;
            }
            LevelDataList().levelDatas[LevelDataList().levelDatas.IndexOf(existing)] = ld;
        }
        else
        {
            LevelDataList().levelDatas.Add(ld);
        }
        LevelDataList().levelDatas.Sort();
    }
    public static int CalcAverageLineBreaks(int index)
    {
        Level level = Level(index);
        int lineBreaks = -1;
        int[] rowsItemAmount = new int[level.rows];
        int[] columnsItemAmount = new int[level.columns];
        TileDict td = new TileDict();
        foreach (var v in level.tileDict)
        {
            td.Add(v.Key, (string)v.Value.Clone());
        }
        do
        {
            for (int r = 0; r < level.rows; r++)
            {
                int itemCount = 0;
                for (int c = 0; c < level.columns; c++)
                {
                    Vector2 pos = new Vector2(r, c);
                    if (td[pos] != "")
                    {
                        itemCount += GTile.TotalLivesOfTile(td, pos);
                    }
                }
                rowsItemAmount[r] = itemCount;
            }
            for (int c = 0; c < level.columns; c++)
            {
                int itemCount = 0;
                for (int r = 0; r < level.rows; r++)
                {
                    Vector2 pos = new Vector2(r, c);
                    if (td[pos] != "")
                    {
                        itemCount += GTile.TotalLivesOfTile(td, pos);
                    }
                }
                columnsItemAmount[c] = itemCount;
            }

            int maxIndex;
            if (rowsItemAmount.Max() > columnsItemAmount.Max())
            {
                maxIndex = rowsItemAmount.ToList().IndexOf(rowsItemAmount.Max());
                for (int i = 0; i < level.columns; i++)
                {
                    td.Hit(new Vector2(maxIndex, i));
                }
            }
            else
            {
                maxIndex = columnsItemAmount.ToList().IndexOf(columnsItemAmount.Max());
                for (int i = 0; i < level.rows; i++)
                {
                    td.Hit(new Vector2(i, maxIndex));
                }
            }
            lineBreaks++;
        }
        while (rowsItemAmount.Max() > 0 && columnsItemAmount.Max() > 0);

        if (level.groupDict.ContainsKey("bomb"))
        {
            lineBreaks += level.groupDict["bomb"];
        }
        if (level.groupDict.ContainsKey("match"))
        {
            return Mathf.Max(lineBreaks, level.groupDict["match"]);
        }
        return lineBreaks;
        //return (int)(lineBreaks * (level.rows + level.columns) * 0.5f / AverageBlockSize());
    }
    public static int LevelIndex()
    {
        return PlayerPrefs.GetInt("levelindex", 1);
    }
    public static void LevelUp()
    {
        SetIsLevelUp(true);
        if (IsMaxLevel()) return;
        PlayerPrefs.SetInt("levelindex", LevelIndex() + 1);
    }
    public static bool IsMaxLevel()
    {
        return LevelIndex() > Resources.Load<LevelList>("Level List").levels.Count - 1;
    }
    public static bool IsLevelUp()
    {
        if (IsMaxLevel())
        {
            return false;
        }
        return PlayerPrefs.GetInt("islevelup", 0) == 1 ? true : false;
    }
    public static void SetIsLevelUp(bool value)
    {
        PlayerPrefs.SetInt("islevelup", value ? 1 : 0);
    }
    public static List<string> GoalList(this Level l)
    {
        if (l != null)
        {
            List<string> goalNames = new List<string>();
            foreach (string name in l.groupDict.Keys)
            {
                if (!goalNames.Contains(name))
                {
                    goalNames.Add(name);
                }
            }
            return goalNames;
        }
        return null;
    }
    public static List<string> ItemList(this Level l)
    {
        if (l != null)
        {
            List<string> itemNames = new List<string>();
            foreach (Vector2 key in l.tileDict.Keys)
            {
                string[] names = l.tileDict.ItemNamesAtPos(key);
                foreach (string name in names)
                {
                    if (!itemNames.Contains(name))
                    {
                        itemNames.Add(name);
                    }
                }
            }
            return itemNames;
        }
        return null;
    }
    public static bool ContainsGoalTag(this Level l, string goalTag)
    {
        if (l != null)
        {
            return l.GoalList().Exists(o => o == goalTag);
        }
        return false;
    }
    public static bool ContainsItemTag(this Level l, string itemTag)
    {
        if (l != null)
        {
            return l.ItemList().Exists(o => o == itemTag);
        }
        return false;
    }
    public static LevelList LevelList()
    {
        return Resources.Load<LevelList>("Level List");
    }
    public static LevelDataList LevelDataList()
    {
        return Resources.Load<LevelDataList>("Level Data List");
    }

    /*
    public static bool IsFirstStart()
    {
        return !PlayerPrefs.HasKey("firststart") && LevelIndex() == 1;
    }
    public static void DisableFirstStart()
    {
        PlayerPrefs.SetInt("firststart", 0);
    }
    */
}

public class LevelComparer : IComparer<Level>
{
    public int Compare(Level x, Level y)
    {
        return x.index.CompareTo(y.index);
    }
}

public enum LevelState
{
    None,
    Running,
    Paused,
    Over
}

public enum LevelExit
{
    None,
    OutOfMoves,
    BombExplodes,
    Quit,
    Win
}