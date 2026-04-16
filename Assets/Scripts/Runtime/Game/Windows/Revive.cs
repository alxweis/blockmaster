using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Revive : Window
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] BuyRevive reviveButton;
    bool continued, mobileShopOpen;

    void Start()
    {
        StartCoroutine(LateStart());
    }

    IEnumerator LateStart()
    {
        yield return new WaitForEndOfFrame();
        reviveButton.SetPrice(100 * (int)Mathf.Pow(2, LevelManager.Instance.Revives()));
        StartCoroutine(ActivateCloseButton());
    }

    IEnumerator ActivateCloseButton()
    {
        float t = 0f;
        float dur = 1.6f;
        Image fill = reviveButton.transform.GetChild(0).GetComponent<Image>();
        while (t < dur)
        {
            while (mobileShopOpen) yield return null;
            t += Time.deltaTime;
            fill.fillAmount = Mathf.Clamp01(t / dur);
            yield return null;
        }
        fill.fillAmount = 1f;
        reviveButton.button.interactable = false;
        if(!continued) Deactivate();
    }

    public override void Deactivate()
    {
        WindowManager.Instance.Activate("Loose");
        base.Deactivate();
    }

    public void OnContinue()
    {
        continued = true;
        GCoins.RemoveCoins(reviveButton.Price());
        GameBoard.Instance.Revive();
        base.Deactivate();
    }

    public void StopTimer()
    {
        mobileShopOpen = true;
    }

    public int Price()
    {
        return reviveButton.Price();
    }
}
