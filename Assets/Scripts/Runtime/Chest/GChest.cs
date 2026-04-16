using System.Collections.Generic;
using UnityEngine;

public static class GChest
{
    public static ChestConfig ChestConfig()
    {
        return Resources.Load<ChestConfig>("Chest Config");
    }

    public static Chest Chest(ChestType type)
    {
        return ChestConfig().chests.Find(o => o.type == type);
    }

    public static Reward[] GetRandomRewards(ChestType type)
    {
        Chest chest = Chest(type);
        if (chest == null) return null;

        List<Reward> rews = new List<Reward>();
        foreach (ChestReward r in chest.totalRewards)
        {
            int a = r.minAmount;
            while (a <= r.maxAmount)
            {
                Reward x = new Reward(r.type, a);
                int prob = r.probMeasure + r.probStep * Mathf.CeilToInt((r.maxAmount - a) / (float)r.amountStep);
                for (int i = 0; i < prob; i++)
                {
                    rews.Add(x);
                }

                if (a == r.maxAmount) break;

                a += r.amountStep;
                a = Mathf.Clamp(a, r.minAmount, r.maxAmount);
            }
        }

        Reward[] rewards = new Reward[chest.rewardCount];
        for (int i = 0; i < chest.rewardCount; i++)
        {
            var x = rews[Random.Range(0, rews.Count)];
            rewards[i] = x;
            rews.RemoveAll(o => o.type == x.type);
        }
        return rewards;
    }
}

[System.Serializable]
public class Chest
{
    public ChestType type;
    public float spawnProb;
    public int price;
    public int rewardCount;
    public Sprite iconClosed;
    public Sprite iconOpen;
    public List<ChestReward> totalRewards;

    public bool ShouldPayout()
    {
        if (GChestStorage.ChestCount() >= GChest.ChestConfig().maxChestCount) return false;

        if (Random.value < spawnProb || GetProbIndex() * spawnProb >= 1f)
        {
            ResetProbIndex();
            return true;
        }
        IncreaseProbIndex();
        return false;
    }

    string ProbIndexId()
    {
        return type.ToString().ToLower() + "chest";
    }
    int GetProbIndex()
    {
        return PlayerPrefs.GetInt(ProbIndexId(), 0);
    }
    void SetProbIndex(int value)
    {
        PlayerPrefs.SetInt(ProbIndexId(), value);
    }
    void IncreaseProbIndex()
    {
        SetProbIndex(GetProbIndex() + 1);
    }
    void ResetProbIndex()
    {
        PlayerPrefs.DeleteKey(ProbIndexId());
    }

    public string Name()
    {
        return type.ToString();
    }
}

public enum ChestType
{
    None = 0,
    Small = 1,
    Big = 2,
    Star = 3,
    Magic = 4
}