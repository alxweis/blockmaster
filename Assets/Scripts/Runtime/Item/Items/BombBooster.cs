using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class BombBooster : ItemBehaviour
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
        GetComponent<SortingGroup>().sortingOrder = (int)SelectedStartBooster.Cracker + 9;
        InputManager.Instance.Lock();
        GameBoard.Instance.AddRunningAction();

        Sequence s = DOTween.Sequence();
        s
            .Append(transform.DOScale(Vector2.one * 2f, 0.5f)).SetDelay(0.3f) // 0.4f
            .Join(transform.DOShakePosition(1.2f, 0.18f, 50))
            .OnComplete(() =>
            {
                Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Cookie/BombExplode"), transform.position, Quaternion.identity);
                DestroyImmediate(gameObject);
                GameBoard.Instance.CrackerBooster(3, holder.pos);
                GameBoard.Instance.RemoveRunningAction();
                InputManager.Instance.Unlock();
            });
        s.Play();
    }
}
