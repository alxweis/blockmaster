using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class GoalInfo : MonoBehaviour
{
    [SerializeField] Transform goalContainer;
    [SerializeField] RectTransform main;
    [SerializeField] Image background;
    Sequence seq;

    public void Init(List<GoalDisplay> displays)
    {
        InputManager.Instance.Unlock();

        foreach (GoalDisplay gd in displays)
        {
            Instantiate(gd, goalContainer, false);
        }

        float y = (transform.parent.GetComponent<RectTransform>().sizeDelta.y + main.sizeDelta.y) * 0.5f;
        GameBoard.Instance.AddRunningAction();
        seq = DOTween.Sequence();
        seq
            .OnStart(() =>
            {
                gameObject.SetActive(true);
                main.anchoredPosition = new Vector2(0f, y);
            })
            .Append(main.DOLocalMoveY(20f, 0.2f))
            .Append(main.DOLocalMoveY(-20f, 0.8f))
            .Append(main.DOLocalMoveY(-y, 0.2f))
            .OnComplete(() =>
            {
                InputManager.Instance.Lock();
                background.DOFade(0f, 0.2f).OnComplete(() =>
                {
                    GameBoard.Instance.RemoveRunningAction();
                    Destroy(gameObject);
                });
            });
        seq.Play();
    }

    public void OnSkip()
    {
        if(seq != null)
        {
            seq.Complete();
        }
    }
}
