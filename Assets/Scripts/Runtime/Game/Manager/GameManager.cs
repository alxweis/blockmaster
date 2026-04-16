using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : Singleton<GameManager>
{
    [HideInInspector] public ChestStorage chestStorage;

    void Awake()
    {
        GTime.InitTime();
        GChestStorage.LoadChestStorage();
    }

    public void AddCoins(int amount, Vector2 origin)
    {
        if (amount == 0) return;
        GCoins.AddCoins(amount);
        ParticleManager.Instance.EmitRewardCollectEffect(new Reward(RewardType.Currency_Coins, amount), origin);
    }
    public void AddLives(int amount, Vector2 origin)
    {
        if (amount == 0) return;
        GLive.AddLive(amount);
        ParticleManager.Instance.EmitRewardCollectEffect(new Reward(RewardType.Currency_Lives, amount), origin);
    }
    public void AddReward(Reward reward, Vector2 origin, UnityAction onCollectExtension = null)
    {
        if (reward == null || reward.type == RewardType.None || reward.amount == 0) return;
        ParticleManager.Instance.EmitRewardCollectEffect(reward, origin, onCollectExtension);
    }
    public void AddChest(ChestType type, int amount, Vector2 origin)
    {
        if (type == ChestType.None || amount == 0) return;
        GChestStorage.AddChestToStorage(new ChestBonus(type), amount);
        ParticleManager.Instance.EmitRewardCollectEffect(new Reward(type.ToRewardType(), amount), origin);
    }

    public void PayoutPendingLevelReward(int coinReward, ChestType chestReward, int starReward)
    {
        StartCoroutine(CPayoutPendingLevelReward(coinReward, chestReward, starReward));
    }
    IEnumerator CPayoutPendingLevelReward(int coinReward, ChestType chestReward, int starReward)
    {
        InputManager.Instance.AddRunningAction();
        AddCoins(coinReward, Vector2.zero);
        yield return new WaitForSeconds(0.3f);
        AddChest(chestReward, 1, Vector2.zero);
        yield return new WaitForSeconds(0.3f);
        StarChestRewardButton.Instance.IncreaseProgress(starReward);
        yield return new WaitForSeconds(0.5f);
        InputManager.Instance.RemoveRunningAction();
    }

    void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            PlayerPrefs.Save();
        }
    }

    void OnApplicationQuit()
    {
        if (GTutorial.IsActive())
        {
            GGenerics.DeleteAll();
        }
        GTime.TerminateTime();
        GChestStorage.SaveChestStorage();
    }
}
