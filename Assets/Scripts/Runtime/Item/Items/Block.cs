using UnityEngine;

public class Block : ItemBehaviour
{
    void Start()
    {
        lives = item.TotalLives();
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr.sprite == null)
        {
            sr.sprite = item.icon;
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

    }

    public override void Destroy()
    {
        ParticleSystem ps = Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Block/BlockPartilces"), transform.position, Quaternion.identity);
        var main = ps.main;
        main.startColor = GConfig.Config().BlockColor(GetComponent<SpriteRenderer>().sprite.name.Replace("(Clone)", ""));
        DestroyImmediate(gameObject);
    }
}
