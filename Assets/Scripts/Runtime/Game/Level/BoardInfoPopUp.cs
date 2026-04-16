using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BoardInfoPopUp : Singleton<BoardInfoPopUp>
{
    [SerializeField] Animator anim;
    [SerializeField] TextMeshProUGUI motivationText;
    bool blockMotivation;
    List<string> motivationWords;
    int i;

    void Start()
    {
        motivationWords = MotivationWords();
        motivationWords.Shuffle();
    }

    public void ShowMotivationText(bool forceToShow = false)
    {
        if (!forceToShow)
        {
            if (blockMotivation) return;
            blockMotivation = true;
            Invoke("UnblockMotivation", 5f);
        }
        StartCoroutine(CShowMotivationText());
    }
    IEnumerator CShowMotivationText()
    {
        InputManager.Instance.AddRunningAction();
        motivationText.text = MotivationWord();
        anim.SetTrigger("Motivate");
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        InputManager.Instance.RemoveRunningAction();
    }

    void UnblockMotivation()
    {
        blockMotivation = false;
    }

    List<string> MotivationWords()
    {
        return new List<string>
        {
            "SUPER",
            "SWEET",
            "GREAT",
            "SUPERB",
            "DIVINE",
            "BRILLIANT",
            "AWESOME",
            "AMAZING"
        };
    }

    string MotivationWord()
    {
        string s = motivationWords[i];
        i = (i == motivationWords.Count - 1) ? 0 : i + 1;
        return s;
    }
}
