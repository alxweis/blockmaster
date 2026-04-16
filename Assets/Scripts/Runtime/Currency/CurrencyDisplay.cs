using DG.Tweening;
using TMPro;
using UnityEngine;

public class CurrencyDisplay : MonoBehaviour
{
    public Currency currency;
    public TextMeshProUGUI text;

    void Start()
    {
        UpdateDisplay();
    }

    public void EnableDisplay()
    {
        gameObject.SetActive(true);
        UpdateDisplay();
    }
    public virtual void UpdateDisplay()
    {
        text.text = GCurrency.BalanceText(currency);
    }
    public void DisableDisplay()
    {
        gameObject.SetActive(false);
    }

    public void OnPlus()
    {
        if(currency == Currency.Coins)
        {
            if (GScene.CurScene() == Scene.Home && WindowManager.Instance.WindowCount() == 0)
            {
                Navi.Instance.SwitchMenu(Menu.Shop);
            }
            else
            {
                WindowManager.Instance.Activate("MobileShop");
            }
        }
        else if (currency == Currency.Lives)
        {
            WindowManager.Instance.Activate("LivesShop");
        }
    }

    public void CountUp(int amount)
    {
        int animateAmount = GCurrency.Balance(currency) - amount;
        float dur = Mathf.Min(amount * 0.1f, 0.3f);

        Sequence highlight = DOTween.Sequence();
        highlight
            .Append(text.transform.DOScale(new Vector2(1.2f, 1f), 0.05f))
            .SetLoops(-1, LoopType.Yoyo)
            .OnKill(() => { text.transform.localScale = Vector2.one; });
        highlight.Play();

        Sequence seq = DOTween.Sequence();
        seq
            .Append(DOTween.To(() => animateAmount, x => animateAmount = x, GCurrency.Balance(currency), dur)
            .OnUpdate(() =>
            {
                text.text = animateAmount.ToNString();
            }))
            .OnComplete(() => { highlight.Kill(); UpdateDisplay(); });
        seq.Play();
    }
}
