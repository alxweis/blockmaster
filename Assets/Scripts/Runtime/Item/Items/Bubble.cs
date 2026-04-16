using UnityEngine;

public class Bubble : ItemBehaviour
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
        Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Bubble/Destroy_Bubble"), transform.position, Quaternion.identity);
        DestroyImmediate(gameObject);
    }
}
