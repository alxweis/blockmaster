using System;
using UnityEngine;

public class InfiniteLivesButton : BuyButton
{
    [SerializeField] LiveShop livesShop;
    [SerializeField] int minutes;

    void Awake()
    {
        SetBuyCondition(() => true);
    }

    public override void EnableBuy()
    {
        if (IsHome())
        {
            OnClick(() =>
            {
                CoinManager.Instance.BuyWithCoins(Price());
                LivesManager.Instance.EnableInfiniteLives(Time());
                livesShop.UpdateAll();
            });
        }
        else
        {
            OnClick(() =>
            {
                GCoins.BuyWithCoins(Price());
                GLive.EnableInfiniteLive(Time());
                livesShop.UpdateAll();
            });
        }
    }

    TimeSpan Time()
    {
        return TimeSpan.FromMinutes(minutes);
    }
}
