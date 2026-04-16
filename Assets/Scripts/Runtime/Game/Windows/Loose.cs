using TMPro;
using UnityEngine;

public class Loose : Window
{
    [SerializeField] TextMeshProUGUI levelText;

    void Start()
    {
        levelText.text = "Level " + GLevel.LevelIndex().ToString();
    }

    public override void Deactivate()
    {
        SceneLoader.Instance.LoadScene("Home");
    }

    public void OnRestartButton()
    {
        if (GLive.CanPlay())
        {
            StartBoosterManager.Instance.SetStartBooster();
            SceneLoader.Instance.LoadScene("Level");
        }
        else
        {
            WindowManager.Instance.Activate("LivesShop", WindowIntention.RestartLevel);
        }
    }
}
