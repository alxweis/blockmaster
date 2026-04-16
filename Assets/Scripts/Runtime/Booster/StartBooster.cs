using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartBooster : MonoBehaviour
{
    public SelectedStartBooster selectedBooster;
    public TextMeshProUGUI text;
    public GameObject check;
    public delegate int BoosterAmountDelegate();
    public BoosterAmountDelegate Amount;
    Toggle toggle;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
    }

    void OnEnable()
    {
        if (selectedBooster == SelectedStartBooster.Bonbon)
        {
            Amount = GBooster.Bonbon;
        }
        else if (selectedBooster == SelectedStartBooster.Cracker)
        {
            Amount = GBooster.Cracker;
        }
        else if (selectedBooster == SelectedStartBooster.Cookie)
        {
            Amount = GBooster.Cookie;
        }
        else
        {
            return;
        }

        GBooster.SetBoosterText(text, Amount());
    }

    public void OnBooster(bool value)
    {
        if (Amount() > 0)
        {
            toggle.isOn = value;
            text.gameObject.SetActive(!value);
            check.SetActive(value);
            GetComponent<Image>().color = value ? GConfig.Config().selectedBoosterButtonColor : GConfig.Config().normalBoosterButtonColor;
        }
        else
        {
            if(selectedBooster == SelectedStartBooster.Bonbon)
            {
                WindowManager.Instance.Activate("BonbonBooster");
            }
            else if(selectedBooster == SelectedStartBooster.Cracker)
            {
                WindowManager.Instance.Activate("BombBooster");
            }
            else if (selectedBooster == SelectedStartBooster.Cookie)
            {
                WindowManager.Instance.Activate("CookieBooster");
            }
            toggle.isOn = false;
        }
    }

    public bool IsOn()
    {
        return toggle.isOn;
    }

    public void SetToggle(bool value)
    {
        toggle.interactable = value;
    }
}
