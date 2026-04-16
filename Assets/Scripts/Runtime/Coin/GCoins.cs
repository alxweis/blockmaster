using UnityEngine;

public static class GCoins
{
    public static int Coins()
    {
        return PlayerPrefs.GetInt("coins", 0);
    }
    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt("coins", Coins() + amount);
    }
    public static void RemoveCoins(int amount)
    {
        PlayerPrefs.SetInt("coins", Mathf.Max(Coins() - amount, 0));
    }
    public static bool CanBuyWithCoins(int price)
    {
        if (Coins() >= price)
        {
            return true;
        }
        return false;
    }
    public static void BuyWithCoins(int price)
    {
        if (CanBuyWithCoins(price))
        {
            RemoveCoins(price);

            var cds = GCurrency.AllCurrencyDisplays(Currency.Coins);
            if (cds != null)
            {
                foreach (CurrencyDisplay i in cds)
                {
                    i.text.text = CoinText();
                }
            }
        }
    }
    public static string CoinText()
    {
        return Coins().ToNString();
    }
}