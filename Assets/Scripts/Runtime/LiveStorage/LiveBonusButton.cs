using TMPro;
using UnityEngine;

public class LiveBonusButton : MonoBehaviour
{
    public string id;
    public TextMeshProUGUI mainText, subText;

    public void OnCollect()
    {
        if (GLive.InfiniteLives())
        {
            InfoPopUpManager.Instance.ShowInfo("You have infinite lives");
            return;
        }
        else if (GLive.IsMaxLive())
        {
            InfoPopUpManager.Instance.ShowInfo("Your lives are full");
            return;
        }

        GameManager.Instance.AddLives(1, transform.GetChild(1).position);

        GLiveStorage.RemoveLiveFromStorage(id);
        Destroy(gameObject);
    }
}
