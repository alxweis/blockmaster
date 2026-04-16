using UnityEngine;

public class Balloon : ItemBehaviour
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
        Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Balloon/Destroy_Balloon"), transform.position, Quaternion.identity);
        DestroyImmediate(gameObject);
    }
}
