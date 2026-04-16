using TMPro;
using UnityEngine;

public class InfoPopUpManager : Singleton<InfoPopUpManager>
{
    [SerializeField] TextMeshProUGUI text;
    Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void ShowInfo(string s)
    {
        if (s == "") return;
        text.text = s;
        anim.SetTrigger("Show");
    }
}
