using UnityEngine;

public class Woodbox : ItemBehaviour
{
    void Start()
    {
        if (lives > 1)
        {
            GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Art/Items/Woodbox_" + lives.ToString());
        }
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
        GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Art/Items/Woodbox_" + lives.ToString());
        Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Woodbox/Hit_Woodbox"), transform.position, Quaternion.identity);
    }

    public override void Destroy()
    {
        Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Woodbox/Destroy_Woodbox"), transform.position, Quaternion.identity);
        DestroyImmediate(gameObject);
    }
}
