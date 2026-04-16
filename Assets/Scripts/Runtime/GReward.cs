using UnityEngine;
using UnityEngine.Events;

public static class GReward
{
    public static Sprite Icon(this RewardType type)
    {
        if (type.IsChestType())
        {
            return GChest.Chest(type.ToChestType()).iconClosed;
        }

        if (type.IsCurrencyType())
        {
            return GCurrency.MultyIcon(type.ToCurrencyType());
        }
        else if (type == RewardType.Lives)
        {
            return GCurrency.MultyIcon(Currency.Lives);
        }

        string path = type.ResourcePath();
        return path != "" ? Resources.Load<Sprite>(path) : null;
    }

    public static Vector2 Target(this RewardType type)
    {
        if (type.IsChestType())
        {
            return Navi.Instance.Find("chests").instance.transform.position;
        }
        else if (type.IsCurrencyType())
        {
            return GCurrency.CurrencyDisplay(type.ToCurrencyType()).transform.GetChild(0).position;
        }
        else if (type == RewardType.Lives)
        {
            return Navi.Instance.BarToggle(Menu.Lives).transform.position;
        }
        else if (type == RewardType.Star)
        {
            return Navi.Instance.Find("starchestreward").instance.transform.position;
        }
        return Navi.Instance.BarToggle(Menu.Play).transform.position;
    }

    public static void Payout(this Reward reward)
    {
        if (reward.IsPayedOut()) return;

        int amount = reward.amount;
        switch (reward.type)
        {
            case RewardType.None:
                break;
            #region StartBooster
            case RewardType.StartBooster_Bonbon:
                GBooster.AddBonbon(amount);
                break;
            case RewardType.StartBooster_Cracker:
                GBooster.AddCracker(amount);
                break;
            case RewardType.StartBooster_Cookie:
                GBooster.AddCookie(amount);
                break;
            #endregion
            #region LevelBooster
            case RewardType.LevelBooster_Flash:
                GBooster.AddFlash(amount);
                break;
            case RewardType.LevelBooster_Rocket:
                GBooster.AddRocket(amount);
                break;
            case RewardType.LevelBooster_Dice:
                GBooster.AddDice(amount);
                break;
            case RewardType.LevelBooster_Hammer:
                GBooster.AddHammer(amount);
                break;
            #endregion
            case RewardType.Lives:
                GLiveStorage.AddLiveToStorage(new LiveBonus("Extra Live", "Chest Reward!"), amount);
                break;
            #region Currency
            case RewardType.Currency_Lives:
                GLive.AddLive(amount);
                break;
            case RewardType.Currency_Coins:
                GCoins.AddCoins(amount);
                break;
            #endregion
            default:
                break;
        }
        reward.SetPayedOut();
    }

    public static void PayoutPendingLevelReward()
    {
        if (!IsLevelReward()) return;

        if(GScene.CurScene() == Scene.Home)
        {
            GameManager.Instance.PayoutPendingLevelReward(GetCoinReward(), GetChestReward(), GetStarReward());
        }
        else
        {
            GCoins.AddCoins(GetCoinReward());
            GChestStorage.AddChestToStorage(new ChestBonus(GetChestReward()), 1);
        }

        SetCoinReward(0);
        SetChestReward(ChestType.None);
        SetStarReward(0);
        SetIsLevelReward(false);
    }

    #region Level Reward
    public static void SetIsLevelReward(bool value)
    {
        PlayerPrefs.SetInt("levelreward", value ? 1 : 0);
    }
    public static bool IsLevelReward()
    {
        return PlayerPrefs.GetInt("levelreward", 0) == 1 ? true : false;
    }

    public static void SetCoinReward(int reward)
    {
        PlayerPrefs.SetInt("coinreward", reward);
    }
    public static int GetCoinReward()
    {
        return PlayerPrefs.GetInt("coinreward", 0);
    }

    public static void SetChestReward(ChestType type)
    {
        PlayerPrefs.SetInt("chestreward", (int)type);
    }
    public static ChestType GetChestReward()
    {
        return (ChestType)PlayerPrefs.GetInt("chestreward", 0);
    }

    public static void SetStarReward(int reward)
    {
        PlayerPrefs.SetInt("starreward", reward);
    }
    public static int GetStarReward()
    {
        return PlayerPrefs.GetInt("starreward", 0);
    }
    #endregion

    public static string ResourcePath(this RewardType type)
    {
        if (type == RewardType.None) return "";
        return "Art/" + string.Join("/", type.ToString().Split("_"));
    }

    public static ChestType ToChestType(this RewardType type)
    {
        string[] path = type.ToString().Split("_");
        if(path != null && path.Length == 2 && path[0] == "Chest")
        {
            return path[1].ParseEnum<ChestType>();
        }
        return ChestType.None;
    }
    public static RewardType ToRewardType(this ChestType type)
    {
        return ("Chest_" + type.ToString()).ParseEnum<RewardType>();
    }
    public static Currency ToCurrencyType(this RewardType type)
    {
        string[] path = type.ToString().Split("_");
        if (path != null && path.Length == 2 && path[0] == "Currency")
        {
            return path[1].ParseEnum<Currency>();
        }
        return Currency.None;
    }

    public static bool IsChestType(this RewardType type)
    {
        return ToChestType(type) != ChestType.None;
    }
    public static bool IsCurrencyType(this RewardType type)
    {
        return type.ToCurrencyType() != Currency.None;
    }

    public static NotifyMark TargetNotifyMark(this RewardType type)
    {
        if (type == RewardType.Lives)
        {
            return Navi.Instance.BarElement(Menu.Lives).GetNotifyMark();
        }
        else if (type == RewardType.Currency_Coins)
        {
            return null;
        }
        else if (type.ToChestType() != ChestType.None)
        {
            return Navi.Instance.Find("chests").GetNotifyMark();
        }
        return null;
    }

    public static RewardVisual Visual()
    {
        return Resources.Load<RewardVisual>("Prefabs/UI/Level/RewardVisual");
    }
    public static RewardEffect Effect()
    {
        return Resources.Load<RewardEffect>("Prefabs/Effects/RewardEffect");
    }
}

[System.Serializable]
public class Reward
{
    public RewardType type;
    public int amount;
    bool payedOut;

    public Reward(RewardType type, int amount)
    {
        this.type = type;
        this.amount = amount;
    }

    public string Text()
    {
        string prefix = type.IsCurrencyType() || type == RewardType.Lives ? "+" : "x";
        return prefix + amount.ToShortNString();
    }

    public Sprite Icon()
    {
        return type.Icon();
    }

    public Vector2 Target()
    {
        return type.Target();
    }

    public UnityAction OnCollect(UnityAction onCollectExtension)
    {
        return () =>
        {
            // Count Up Currency
            if(type.IsCurrencyType())
            {
                GCurrency.CountUp(type.ToCurrencyType(), amount);
            }

            // Notify
            var nm = type.TargetNotifyMark();
            if (nm != null) nm.Add(NotifyReason.ClickHere);

            if(onCollectExtension != null) onCollectExtension.Invoke();
        };
    }

    public bool IsPayedOut()
    {
        return payedOut;
    }
    public void SetPayedOut()
    {
        payedOut = true;
    }
}

[System.Serializable]
public class ChestReward
{
    public RewardType type;
    public int minAmount, maxAmount, amountStep, probMeasure, probStep;

    public ChestReward(RewardType type, int minAmount, int maxAmount, int amountStep, int probMeasure, int probStep)
    {
        this.type = type;
        this.minAmount = minAmount;
        this.maxAmount = maxAmount;
        this.amountStep = amountStep;
        this.probMeasure = probMeasure;
        this.probStep = probStep;
    }
}

public enum RewardType
{
    None,

    StartBooster_Bonbon,
    StartBooster_Cracker,
    StartBooster_Cookie,

    LevelBooster_Flash,
    LevelBooster_Rocket,
    LevelBooster_Dice,
    LevelBooster_Hammer,

    Currency_Lives,
    Currency_Coins,

    Lives,

    Chest_Small,
    Chest_Big,
    Chest_Star,
    Chest_Magic,

    Star,
    Item
}
