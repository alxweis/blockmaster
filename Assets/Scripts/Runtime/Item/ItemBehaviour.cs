using UnityEngine;

public abstract class ItemBehaviour : MonoBehaviour
{
    [HideInInspector] public Item item;
    [HideInInspector] public int lives;
    [HideInInspector] public Tile holder;
    [HideInInspector] public bool visDestroyed;

    [HideInInspector] public bool preDestroyed { get { return lives < 1; } }

    void Start()
    {

    }

    public abstract void PreHit(int amount = 1);

    public void VisHit(int amount = 1)
    {
        if (preDestroyed)
        {
            Destroy();
        }
        else
        {
            Hit(amount);
        }
    }

    public abstract void OnMove();

    protected abstract void Hit(int amount = 1);

    public abstract void Destroy();
}