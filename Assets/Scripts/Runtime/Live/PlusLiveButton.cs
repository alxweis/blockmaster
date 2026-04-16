using UnityEngine;

public class PlusLiveButton : BuyButton
{
    [SerializeField] LiveShop livesShop;
    [SerializeField] int amount;
    [SerializeField] bool canBeHidden;

    void Awake()
    {
        SetBuyCondition(() => !GLive.InfiniteLives() && !GLive.IsMaxLive());
    }

    public override void EnableBuy()
    {
        if (canBeHidden)
        {
            transform.parent.gameObject.SetActive(true);
        }

        if (amount == 0)
        {
            SetPrice(100 * (GConfig.Config().maxHealth - GLive.Lives()));
        }

        if (IsHome())
        {
            OnClick(() =>
            {
                CoinManager.Instance.BuyWithCoins(Price());
                LivesManager.Instance.AddLive(Amount());
                livesShop.UpdateAll();
            });
        }
        else
        {
            OnClick(() =>
            {
                GCoins.BuyWithCoins(Price());
                GLive.AddLive(Amount());
                LevelManager.Instance.UpdateHealthText();
                livesShop.UpdateAll();
            });
        }
    }

    public override void DisableBuy()
    {
        if (canBeHidden)
        {
            transform.parent.gameObject.SetActive(false);
        }
        else
        {
            if (GLive.InfiniteLives())
            {
                OnClick(() => InfoPopUpManager.Instance.ShowInfo("You have infinite lives"));
            }
            else if (GLive.IsMaxLive())
            {
                OnClick(() => InfoPopUpManager.Instance.ShowInfo("Your lives are full"));
            }
        }
    }

    int Amount()
    {
        return amount == 0 ? GConfig.Config().maxHealth : amount;
    }
}