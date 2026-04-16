using UnityEngine;

public abstract class Parasite : ItemBehaviour
{
    void Start()
    {
        ParasiteManager.Instance.Add(this);
    }

    void Update()
    {

    }

    public override void OnMove()
    {

    }

    public override void PreHit(int amount = 1)
    {
        ParasiteManager.Instance.Remove(this);
    }

    protected override void Hit(int amount = 1)
    {

    }

    public override void Destroy()
    {
        string parasiteName = item.name.UppercaseFirst();
        Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/" + parasiteName + "/Destroy_" + parasiteName), transform.position, Quaternion.identity);
        DestroyImmediate(gameObject);
    }
}
