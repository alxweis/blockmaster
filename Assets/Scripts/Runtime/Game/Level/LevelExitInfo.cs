using TMPro;
using UnityEngine;

public class LevelExitInfo : Window
{
    [SerializeField] TextMeshProUGUI infoText;
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        var levelExit = LevelManager.Instance.levelExit;
        if(levelExit == LevelExit.Win)
        {
            infoText.text = "Level completed!";
            animator.SetTrigger("Win");
        }
        else
        {
            string info = "Level failed!";
            if(levelExit == LevelExit.OutOfMoves)
            {
                info = "Out Of Moves!";
            }
            else if(levelExit == LevelExit.BombExplodes)
            {
                info = "Bomb Explodes!";
            }
            infoText.text = info;
            animator.SetTrigger("Loose");
        }
    }

    void Start()
    {
        Invoke("Deactivate", animator.GetCurrentAnimatorClipInfo(0)[0].clip.length);
    }
}
