using UnityEngine;

public class Apple : ItemBehaviour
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
        ParticleManager.Instance.EmitItemCollectEffect(this, amount);
    }

    public override void Destroy()
    {

    }
}