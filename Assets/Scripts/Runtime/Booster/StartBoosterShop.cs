using UnityEngine;

public class StartBoosterShop : Window
{
    [SerializeField] SelectedStartBooster selectedBooster;
    [SerializeField] BuyStartBoosterButton buyButton;

    public void OnBuy()
    {
        GCoins.BuyWithCoins(buyButton.Price());
        int amount = 3;
        if (selectedBooster == SelectedStartBooster.Cracker)
        {
            GBooster.AddCracker(amount);
            StartBoosterManager.Instance.bomb.OnBooster(true);
        }
        else if (selectedBooster == SelectedStartBooster.Bonbon)
        {
            GBooster.AddBonbon(amount);
            StartBoosterManager.Instance.bonbon.OnBooster(true);
        }
        else if (selectedBooster == SelectedStartBooster.Cookie)
        {
            GBooster.AddCookie(amount);
            StartBoosterManager.Instance.cookie.OnBooster(true);
        }
        Deactivate();
    }

    public int Price()
    {
        return buyButton.Price();
    }
}
