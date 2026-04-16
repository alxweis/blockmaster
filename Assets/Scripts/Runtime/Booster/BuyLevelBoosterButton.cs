using UnityEngine;

public class BuyLevelBoosterButton : BuyButton
{
    [SerializeField] LevelBoosterShop boosterShop;

    void Awake()
    {
        SetBuyCondition(() => true);
        SetShopIntention(WindowIntention.LevelBooster);
    }

    public override void DisableBuy()
    {

    }

    public override void EnableBuy()
    {
        OnClick(() => boosterShop.OnBuy());
    }
}
