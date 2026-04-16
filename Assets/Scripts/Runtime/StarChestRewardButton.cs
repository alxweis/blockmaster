using Coffee.UIEffects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StarChestRewardButton : Singleton<StarChestRewardButton>
{
    [SerializeField] Image progressBar;
    [SerializeField] TextMeshProUGUI progressText;
    [SerializeField] int maxProgress;
    int progress;
    Color normalButtonColor;
    Transform buttonTr;

    void Start()
    {
        buttonTr = transform.GetChild(0);
        normalButtonColor = buttonTr.GetComponent<Image>().color;

        progress = GStarChestReward.GetLastProgress();
        UpdateProgress();
    }

    public void IncreaseProgress(int amount)
    {
        progress += amount;
        progress = Mathf.Clamp(progress, 0, maxProgress);

        GameManager.Instance.AddReward(new Reward(RewardType.Star, amount), Vector2.zero, () => UpdateProgress());
    }

    void UpdateProgress()
    {
        progressBar.fillAmount = (float)progress / maxProgress;
        progressText.text = progress.ToString() + "/" + maxProgress.ToString() + "<sprite=2>";

        if(progress == maxProgress)
        {
            buttonTr.GetComponent<UIShiny>().enabled = true;
            buttonTr.GetComponent<Image>().color = GConfig.Config().highlightButtonColor;
        }
        else
        {
            buttonTr.GetComponent<UIShiny>().enabled = false;
            buttonTr.GetComponent<Image>().color = normalButtonColor;
        }
    }

    public void OnButton()
    {
        if(progress == maxProgress)
        {
            ChestType type = ChestType.Star;
            var rewards = GChest.GetRandomRewards(type);

            foreach (Reward reward in rewards)
            {
                reward.Payout();
            }

            ChestMenu.Instance.EnableChestOpening(type, rewards);

            progress = 0;
            UpdateProgress();
        }
        else
        {
            InfoPopUpManager.Instance.ShowInfo("Earn more stars by passing levels");
        }
    }

    void OnDisable()
    {
        GStarChestReward.SetLastProgress(progress);
    }

    public int StarsToClaimForReward()
    {
        return maxProgress - progress;
    }
}

public static class GStarChestReward
{
    public static int GetLastProgress()
    {
        return PlayerPrefs.GetInt("laststarchestrewardprogress", 0);
    }
    public static void SetLastProgress(int value)
    {
        PlayerPrefs.SetInt("laststarchestrewardprogress", value);
    }
}