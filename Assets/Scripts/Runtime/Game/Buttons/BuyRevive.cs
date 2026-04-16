using TMPro;
using UnityEngine;

public class BuyRevive : BuyButton
{
    [SerializeField] Revive revive;
    [SerializeField] TextMeshProUGUI _priceText;

    void Awake()
    {
        priceText = _priceText;

        SetBuyCondition(() => true);
        SetShopIntention(WindowIntention.Revive);
    }

    public override void EnableBuy()
    {
        OnClick(() => revive.OnContinue());
    }

    public override void BeforeMobileShopOpens()
    {
        OnClick(() => revive.StopTimer());
    }
}
