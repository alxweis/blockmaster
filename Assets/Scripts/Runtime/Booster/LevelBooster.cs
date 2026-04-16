using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class LevelBooster : MonoBehaviour, FadeBehaviourUI
{
    public SelectedLevelBooster selectedBooster;
    public GameObject infoPrefab, clone;
    public TextMeshProUGUI text;
    public delegate int BoosterAmountDelegate();
    public BoosterAmountDelegate Amount;

    void Awake()
    {
        if(selectedBooster == SelectedLevelBooster.Flash)
        {
            Amount = GBooster.Flash;
        }
        else if(selectedBooster == SelectedLevelBooster.Rocket)
        {
            Amount = GBooster.Rocket;
        }
        else if(selectedBooster == SelectedLevelBooster.Hammer)
        {
            Amount = GBooster.Hammer;
        }
        else if(selectedBooster == SelectedLevelBooster.Dice)
        {
            Amount = GBooster.Dice;
        }
        else
        {
            return;
        }

        GBooster.SetBoosterText(text, Amount());
    }

    public void OnBooster(bool value)
    {
        if (value)
        {
            if (Amount() > 0)
            {
                LevelBoosterManager.Instance.SetSelectedBooster(selectedBooster);
                text.text = "";
                if (selectedBooster == SelectedLevelBooster.Dice)
                {
                    ShapeBoard.Instance.FadeIn();
                }
                else
                {
                    GameBoard.Instance.FadeIn();
                }
                FadeIn();
                Fade.Instance.MakeCanvasPermeable();
            }
            else
            {
                if(selectedBooster == SelectedLevelBooster.Hammer)
                {
                    WindowManager.Instance.Activate("HammerBooster");
                }
                else if (selectedBooster == SelectedLevelBooster.Flash)
                {
                    WindowManager.Instance.Activate("FlashBooster");
                }
                else if(selectedBooster == SelectedLevelBooster.Rocket)
                {
                    WindowManager.Instance.Activate("RocketBooster");
                }
                else if(selectedBooster == SelectedLevelBooster.Dice)
                {
                    WindowManager.Instance.Activate("DiceBooster");
                }
                GetComponent<Toggle>().isOn = false;
            }
        }
        else
        {
            if(LevelBoosterManager.Instance.GetSelectedBooster() == SelectedLevelBooster.None)
            {
                return;
            }

            LevelBoosterManager.Instance.SetSelectedBooster(SelectedLevelBooster.None);
            GBooster.SetBoosterText(text, Amount());
            if (selectedBooster == SelectedLevelBooster.Dice)
            {
                ShapeBoard.Instance.FadeOut();
            }
            else
            {
                GameBoard.Instance.FadeOut();
            }
            FadeOut("Canvas", 1);
            Fade.Instance.MakeCanvasImpermeable();
        }
    }

    public void Set(bool value)
    {
        GetComponent<Toggle>().isOn = value;
    }

    public void FadeIn()
    {
        GetComponent<Canvas>().FadeIn();
        clone = Fade.Instance.AddContent(infoPrefab, Vector2.zero);
    }

    public void FadeOut(string defaultLayer, int defaultOrder)
    {
        if (clone != null)
        {
            Fade.Instance.RemoveContent(clone);
            clone = null;
        }
        GetComponent<Canvas>().FadeOut(defaultLayer, defaultOrder);
    }
}
