using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GoalIntroduction : Window
{
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] Image goalImage;

    public void Init(ItemGroup group)
    {
        string goalName = group.name.UppercaseFirst();
        nameText.text = "\"" + goalName + "\"";
        descriptionText.text = group.description;
        goalImage.sprite = group.icon;
    }

    public void OnGetIt()
    {
        if(WindowManager.Instance.WindowCount() == 1)
        {
            GameBoard.Instance.StartGame();
        }

        Deactivate();
    }
}
