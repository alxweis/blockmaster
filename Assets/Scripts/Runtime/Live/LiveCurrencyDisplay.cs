using UnityEngine;

public class LiveCurrencyDisplay : CurrencyDisplay
{
    [SerializeField] GameObject infinityIcon;

    public override void UpdateDisplay()
    {
        bool b = GLive.InfiniteLives();
        text.gameObject.SetActive(!b);
        infinityIcon.SetActive(b);

        text.text = GCurrency.BalanceText(currency);
    }
}
