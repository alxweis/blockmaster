using UnityEngine;
using UnityEngine.Events;

public static class GCollectEffect
{
    public static CollectEffect Effect()
    {
        return Resources.Load<CollectEffect>("Prefabs/Effects/CollectEffect");
    }
}
