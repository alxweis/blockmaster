using System.Collections;
using UnityEngine;
using TMPro;

public class PlayButton : Singleton<PlayButton>
{
    TextMeshProUGUI text;
    Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
        text = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        int levelIndex = GLevel.LevelIndex();
        if (GLevel.IsLevelUp())
        {
            text.text = "Level " + (levelIndex - 1);
        }
        else
        {
            text.text = "Level " + levelIndex;
        }
    }

    public void OnPlay()
    {
        WindowManager.Instance.Activate("StartLevel");
    }

    public void LevelUp(bool startNextLevel)
    {
        StartCoroutine(OnLevelUp(startNextLevel));
    }

    IEnumerator OnLevelUp(bool startNextLevel)
    {
        InputManager.Instance.Lock();
        anim.SetTrigger("Pop");
        yield return new WaitForSeconds(0.2f);
        text.text = "Level " + GLevel.LevelIndex();

        yield return new WaitForSeconds(0.4f);
        InputManager.Instance.Unlock();

        if (GRating.CanRate())
        {
            GRating.ShowEnjoy();
        }
        else
        {
            GRating.DecreaseRateCounter();
            if(startNextLevel) OnPlay();
        }
    }
}
