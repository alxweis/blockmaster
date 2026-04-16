using UnityEngine;

public class Box : ItemBehaviour
{
    public override void Destroy()
    {

    }
    
    public override void PreHit(int amount = 1)
    {

    }

    public override void OnMove()
    {

    }

    protected override void Hit(int amount = 1)
    {
        Debug.Log("Emit");
    }
}
