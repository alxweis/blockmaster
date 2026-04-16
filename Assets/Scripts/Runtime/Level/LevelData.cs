using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelData : IComparer<LevelData>
{
    public int index;

    public int bestScore;
    public float bestProgress;

    public LevelData(int _index, int _bestScore, float _bestProgress)
    {
        index = _index;
        bestScore = _bestScore;
        bestProgress = _bestProgress;
    }

    public int Compare(LevelData x, LevelData y)
    {
        return x.index.CompareTo(y.index);
    }
}
