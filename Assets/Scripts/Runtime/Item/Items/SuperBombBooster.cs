using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class SuperBombBooster : ItemBehaviour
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
        GetComponent<SortingGroup>().sortingOrder = (int)SelectedStartBooster.Cookie + 9;
        InputManager.Instance.Lock();
        GameBoard.Instance.AddRunningAction();

        Sequence s = DOTween.Sequence();
        s
            .Append(transform.DOScale(Vector2.one * 2f, 0.7f)).SetDelay(0.3f) // 0.5f
            .Join(transform.DOShakePosition(1.4f, 0.05f, 50, 90, false, false))
            .OnComplete(() =>
            {
                DestroyImmediate(gameObject);
                GameBoard.Instance.CookieBooster(holder.pos);
                GameBoard.Instance.RemoveRunningAction();
                InputManager.Instance.Unlock();
            });
        s.Play();
    }
}
