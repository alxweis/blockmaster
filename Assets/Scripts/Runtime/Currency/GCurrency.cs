using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GCurrency
{
    public static int Balance(Currency currency)
    {
        if (currency == Currency.Coins)
        {
            return GCoins.Coins();
        }
        else if (currency == Currency.Lives)
        {
            return GLive.Lives();
        }
        return 0;
    }
    public static string BalanceText(Currency currency)
    {
        if (currency == Currency.Coins)
        {
            return GCoins.CoinText();
        }
        else if (currency == Currency.Lives)
        {
            return GLive.LiveText();
        }
        return "";
    }
    public static string IconTag(Currency currency)
    {
        if (currency == Currency.Coins)
        {
            return "<sprite=1>";
        }
        else if (currency == Currency.Lives)
        {
            return "<sprite=0>";
        }
        return null;
    }

    public static Sprite SingleIcon(Currency currency)
    {
        if(currency == Currency.Coins)
        {
            return Resources.Load<Sprite>("Art/Currency/Coin");
        }
        else if(currency == Currency.Lives)
        {
            return Resources.Load<Sprite>("Art/Currency/Live");
        }
        return null;
    }
    public static Sprite MultyIcon(Currency currency)
    {
        if (currency == Currency.Coins)
        {
            return Resources.Load<Sprite>("Art/Currency/Coins");
        }
        else if (currency == Currency.Lives)
        {
            return Resources.Load<Sprite>("Art/Currency/Lives");
        }
        return null;
    }

    public static void CountUp(Currency currency, int amount)
    {
        var cds = AllCurrencyDisplays(currency);
        foreach (var cd in cds)
        {
            cd.CountUp(amount);
        }

        if (currency == Currency.Lives && GScene.CurScene() == Scene.Home) LivesManager.Instance.UnfreezeTimer();
    }

    public static CurrencyParticles CurrencyParticles(Currency currency)
    {
        if (currency == Currency.Coins)
        {
            return Resources.Load<CurrencyParticles>("Prefabs/Effects/ParticleSystems/Coin/CoinParticles");
        }
        else if (currency == Currency.Lives)
        {
            return Resources.Load<CurrencyParticles>("Prefabs/Effects/ParticleSystems/Live/LiveParticles");
        }
        return null;
    }

    public static CurrencyDisplay CurrencyDisplay(Currency currency)
    {
        return AllCurrencyDisplays(currency).LastOrDefault();
    }

    public static List<CurrencyDisplay> AllCurrencyDisplays(Currency currency)
    {
        var cds = GameObject.FindObjectsOfType<CurrencyDisplay>().Where(o => o.currency == currency).ToList();
        if (cds == null || cds.Count() == 0) return null;
        return cds;
    }
}

public enum Currency
{
    None,
    Coins,
    Lives
}