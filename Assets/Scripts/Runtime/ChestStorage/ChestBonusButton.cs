using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestBonusButton : MonoBehaviour
{
    public string id;
    public ChestType type;

    public Image icon;
    public TextMeshProUGUI mainText;
    public TextMeshProUGUI subText;

    public void OnOpen()
    {
        var rewards = GChest.GetRandomRewards(type);

        foreach (Reward reward in rewards)
        {
            reward.Payout();
        }

        ChestMenu.Instance.EnableChestOpening(type, rewards);

        GChestStorage.RemoveChestFromStorage(id);
        DestroyImmediate(gameObject);
    }
}
