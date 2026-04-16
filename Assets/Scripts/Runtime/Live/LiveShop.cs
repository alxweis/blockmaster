using TMPro;
using UnityEngine;

public class LiveShop : Window
{
    [SerializeField] TextMeshProUGUI infoText, liveAmountText, liveTimerText;
    [SerializeField] GameObject infinityIcon;
    [SerializeField] BuyButton fillUp, _30minInfLives, _2hInfLives;
    [SerializeField] GameObject storagePanel;

    void Start()
    {
        liveTimerText.gameObject.SetActive(GScene.CurScene() == Scene.Home);
        UpdateStoragePanel();
    }

    void Update()
    {
        if (GLive.Lives() == 0)
        {
            infoText.text = "Fill up your lives to play.";
        }
        else if (GLive.IsMaxLive() && !GLive.InfiniteLives())
        {
            infoText.text = "Your lives are full.";
        }
        else if (GLive.InfiniteLives())
        {
            infoText.text = "You have infinite lives.";
        }
        else
        {
            infoText.text = "";
        }

        bool b = GLive.InfiniteLives();
        liveAmountText.gameObject.SetActive(!b);
        infinityIcon.SetActive(b);

        liveAmountText.text = GLive.LiveText();
        if(liveTimerText.gameObject.activeSelf)
        {
            liveTimerText.text = LivesManager.Instance.timerText.text;
        }
    }

    public void UpdateAll()
    {
        fillUp.UpdateButton();
        _30minInfLives.UpdateButton();
        _2hInfLives.UpdateButton();
        UpdateStoragePanel();
    }

    public void OnStorage()
    {
        var liveBonuses = GLiveStorage.GetLiveStorage().liveBonuses;
        if (liveBonuses != null && liveBonuses.Count > 0)
        {
            if (GScene.CurScene() == Scene.Home)
            {
                LivesManager.Instance.AddLive(1);
            }
            else
            {
                GLive.AddLive(1);
            }

            GLiveStorage.RemoveLiveFromStorage(liveBonuses[0].id);
        }

        UpdateAll();
    }

    void UpdateStoragePanel()
    {
        var liveBonuses = GLiveStorage.GetLiveStorage().liveBonuses;
        storagePanel.SetActive(liveBonuses != null && liveBonuses.Count > 0 && !GLive.IsMaxLive() && !GLive.InfiniteLives());
    }
}
