using UnityEngine;
using UnityEngine.U2D;

public static class GOutline
{
    public static SpriteAtlas GetOutlineAltas()
    {
        return Resources.Load<SpriteAtlas>("Art/Outline/DefaultAtlas");
    }
}
