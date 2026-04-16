using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class BuyButton : MonoBehaviour
{
    [SerializeField] Currency currency;
    [SerializeField] int price;
    [HideInInspector] public Button button;
    [HideInInspector] public TextMeshProUGUI priceText;
    Func<bool> condition, canBuy;
    bool isOn, isOff, isHome, addBuyPrefix;
    float repeatRate = 0.2f;
    WindowIntention shopIntention = WindowIntention.None;

    void Start()
    {
        if (priceText == null)
        {
            priceText = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        }
        button = GetComponent<Button>();
        isHome = GScene.CurScene() == Scene.Home;

        #region Curreny Set Up
        if (currency == Currency.Coins)
        {
            canBuy = () => GCoins.CanBuyWithCoins(price);
        }
        else if(currency == Currency.Lives)
        {
            canBuy = () => GLive.CanBuyWithLives(price);
        }
        else
        {
            button.interactable = false;
            return;
        }
        #endregion

        if (condition == null)
        {
            GLog.LogError("Buying condition can't be null!");
            button.interactable = false;
            return;
        }

        StartCoroutine(LateStart());
    }

    IEnumerator LateStart()
    {
        yield return new WaitForEndOfFrame();

        addBuyPrefix = (GetComponent<RectTransform>().sizeDelta.x / GetComponent<RectTransform>().sizeDelta.y) >= 3f;
        SetPrice(price);
        InvokeRepeating("Check", 0f, repeatRate);
    }

    void Check()
    {
        if (canBuy() && condition())
        {
            if (!isOn)
            {
                button.onClick.RemoveAllListeners();

                EnableBuy();

                isOn = true;
                isOff = false;
            }
        }
        else
        {
            if (!isOff)
            {
                button.onClick.RemoveAllListeners();

                if (!condition())
                {
                    DisableBuy();
                }
                else if (!canBuy())
                {
                    BeforeMobileShopOpens();
                    OnClick(() => WindowManager.Instance.Activate("MobileShop", shopIntention));
                }
                isOff = true;
                isOn = false;
            }
        }
        UpdatePriceText();
    }

    public abstract void EnableBuy();
    public virtual void BeforeMobileShopOpens() { }
    public virtual void DisableBuy() { }

    protected virtual void SetBuyCondition(Func<bool> condition)
    {
        this.condition = condition;
    }
    protected virtual void SetShopIntention(WindowIntention intention)
    {
        shopIntention = intention;
    }

    public void UpdateButton()
    {
        isOn = false;
        isOff = false;
    }

    public bool IsHome()
    {
        return isHome;
    }
    public int Price()
    {
        return price;
    }

    public void SetPrice(int newPrice)
    {
        price = newPrice;
        UpdatePriceText();
    }
    void UpdatePriceText()
    {
        priceText.text =
            //(addBuyPrefix ? "Buy " : "")
            (!canBuy() ? "<color=#" + ColorUtility.ToHtmlStringRGB(Color.red) + ">" : "<color=#" + ColorUtility.ToHtmlStringRGB(Color.white) + ">")
            + price.ToString()
            + "</color>"
            + GCurrency.IconTag(currency);
    }

    protected void OnClick(UnityAction call)
    {
        button.onClick.AddListener(call);
    }
}