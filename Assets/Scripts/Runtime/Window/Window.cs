using UnityEngine;

public class Window : MonoBehaviour
{
    string windowName;
    Animator anim;
    WindowIntention intention;
    [SerializeField] protected bool showCoinDisplay;
    [SerializeField] protected bool snap;

    void Awake()
    {
        if (!snap)
        {
            anim = GetComponent<Animator>();
        }
    }

    public void Show()
    {
        if (showCoinDisplay)
        {
            CurrencyDisplayManager.Instance.coins.EnableDisplay();
        }
        else
        {
            CurrencyDisplayManager.Instance.coins.DisableDisplay();
        }

        if (!snap)
        {
            anim.SetTrigger("Open");
        }
    }

    public void Hide()
    {
        if (showCoinDisplay)
        {
            CurrencyDisplayManager.Instance.coins.DisableDisplay();
        }
        if (!snap)
        {
            anim.SetTrigger("Close");
        }
    }

    public virtual void Deactivate()
    {
        HandleIntention();
        Hide();

        int windowCount = WindowManager.Instance.WindowCount();
        if (windowCount == 1)
        {
            WindowManager.Instance.CloseBackground();
        }
        else
        {
            var win = WindowManager.Instance.container.GetChild(windowCount - 2).GetComponent<Window>();
            if (win.windowName != windowName) win.Show();
        }
        if (!snap)
        {
            Destroy(gameObject, anim.GetCurrentAnimatorStateInfo(0).length);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void HandleIntention()
    {
        if(intention == WindowIntention.StartLevel)
        {
            if (GLive.CanPlay())
            {
                StartBoosterManager.Instance.SetStartBooster();
                SceneLoader.Instance.LoadScene("Level");
            }
            else
            {
                int index = transform.GetSiblingIndex() - 1;
                DestroyImmediate(transform.parent.GetChild(index).gameObject);
            }
        }
        else if(intention == WindowIntention.StartBooster)
        {
            int index = transform.GetSiblingIndex() - 1;
            StartBoosterShop shop = transform.parent.GetChild(index).GetComponent<StartBoosterShop>();
            if (GCoins.CanBuyWithCoins(shop.Price()))
            {
                shop.OnBuy();
            }
            DestroyImmediate(shop.gameObject);
        }
        else if(intention == WindowIntention.LevelBooster)
        {
            int index = transform.GetSiblingIndex() - 1;
            LevelBoosterShop shop = transform.parent.GetChild(index).GetComponent<LevelBoosterShop>();
            if (GCoins.CanBuyWithCoins(shop.Price()))
            {
                shop.OnBuy();
            }
            DestroyImmediate(shop.gameObject);
        }
        else if(intention == WindowIntention.Revive)
        {
            int index = transform.GetSiblingIndex() - 1;
            Revive revive = transform.parent.GetChild(index).GetComponent<Revive>();
            if (GCoins.CanBuyWithCoins(revive.Price()))
            {
                revive.OnContinue();
            }
            else
            {
                WindowManager.Instance.Activate("Loose");
            }
            DestroyImmediate(revive.gameObject);
        }
        else if(intention == WindowIntention.RestartLevel)
        {
            if (GLive.CanPlay())
            {
                StartBoosterManager.Instance.SetStartBooster();
                SceneLoader.Instance.LoadScene("Level");
            }
        }
    }

    public void SetName(string name)
    {
        windowName = name;
    }
    public string GetName()
    {
        return windowName;
    }
    public void SetIntention(WindowIntention i)
    {
        intention = i;
    }
    public WindowIntention GetIntention()
    {
        return intention;
    }
}
