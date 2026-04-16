using TMPro;
using UnityEngine;

public class StartLevel : Window
{
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] Transform goalContainer;
    [SerializeField] Canvas playButton;

    void Start()
    {
        levelText.text = "Level " + GLevel.LevelIndex().ToString();

        GameObject goalDisplay = GGoalDisplay.GoalDisplay();
        ItemGroupDict goalDict = GLevel.CurLevel().groupDict;

        foreach (string name in goalDict.Keys)
        {
            if (!GItemGroup.Group(name).isGoal) continue;
            GoalDisplay clone = Instantiate(goalDisplay, goalContainer, false).GetComponent<GoalDisplay>();
            clone.SetIcon(GItemGroup.Group(name).icon);
            clone.SetAmount(goalDict[name]);
        }

        if (GTutorial.IsActive())
        {
            StartBoosterManager.Instance.DisableAllBoosters();
            if (GTutorial.GetId() == 3)
            {
                playButton.FadeIn();
                Vector2 pos = new Vector3(playButton.transform.position.y, playButton.transform.position.x, 0f);
                var pointer = Instantiate(Resources.Load<Pointer>("Prefabs/UI/Fade/Pointer"), pos, Quaternion.identity);
                pointer.PointAt(pos);
            }
        }
    }

    public void OnPlay()
    {
        if (GLive.CanPlay())
        {
            StartBoosterManager.Instance.SetStartBooster();
            SceneLoader.Instance.LoadScene("Level");
        }
        else
        {
            WindowManager.Instance.Activate("LivesShop", WindowIntention.StartLevel);
        }
    }
}
