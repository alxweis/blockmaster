using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class RocketBooster : ItemBehaviour
{
    void Start()
    {

    }

    void Update()
    {

    }

    public override void OnMove()
    {

    }

    public override void PreHit(int amount = 1)
    {

    }

    protected override void Hit(int amount = 1)
    {

    }

    public override void Destroy()
    {
        GetComponent<SortingGroup>().sortingLayerName = "TileEffects";
        GetComponent<SortingGroup>().sortingOrder = (int)SelectedStartBooster.Bonbon + 9;
        InputManager.Instance.Lock();
        GameBoard.Instance.AddRunningAction();

        Sequence s = DOTween.Sequence();
        s
            .Append(transform.DOScale(Vector2.one * 2f, 0.3f))
            .Append(transform.DOScale(Vector2.one * 1.7f, 0.3f))
            .OnComplete(() =>
            {
                DestroyImmediate(gameObject);
                GameBoard.Instance.BonbonBooster(holder.pos);
                GameBoard.Instance.RemoveRunningAction();
                InputManager.Instance.Unlock();
            });
        s.Play();
    }
}
