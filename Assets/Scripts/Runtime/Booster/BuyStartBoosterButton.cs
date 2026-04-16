using UnityEngine;

public class BuyStartBoosterButton : BuyButton
{
    [SerializeField] StartBoosterShop boosterShop;

    void Awake()
    {
        SetBuyCondition(() => true);
        SetShopIntention(WindowIntention.StartBooster);
    }

    public override void DisableBuy()
    {

    }

    public override void EnableBuy()
    {
        OnClick(() => boosterShop.OnBuy());
    }
}
