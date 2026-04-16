using UnityEngine;

public class LevelBoosterShop : Window
{
    [SerializeField] SelectedLevelBooster selectedBooster;
    [SerializeField] BuyLevelBoosterButton buyButton;

    public void OnBuy()
    {
        GCoins.BuyWithCoins(buyButton.Price());
        int amount = 3;
        if (selectedBooster == SelectedLevelBooster.Flash)
        {
            GBooster.AddFlash(amount);
            LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Flash).Set(true);
        }
        else if (selectedBooster == SelectedLevelBooster.Rocket)
        {
            GBooster.AddRocket(amount);
            LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Rocket).Set(true);
        }
        else if (selectedBooster == SelectedLevelBooster.Hammer)
        {
            GBooster.AddHammer(amount);
            LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Hammer).Set(true);
        }
        else if (selectedBooster == SelectedLevelBooster.Dice)
        {
            GBooster.AddDice(amount);
            LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Dice).Set(true);
        }
        Deactivate();
    }

    public int Price()
    {
        return buyButton.Price();
    }
}
