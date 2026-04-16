using TMPro;
using UnityEngine;

public class CoinManager : Singleton<CoinManager>
{
    [SerializeField] TextMeshProUGUI text;

    void Awake()
    {
        text.text = GCoins.CoinText();
    }

    public void BuyWithCoins(int price)
    {
        GCoins.BuyWithCoins(price);
    }
}
