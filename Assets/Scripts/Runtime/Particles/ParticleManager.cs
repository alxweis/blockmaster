using UnityEngine;
using UnityEngine.Events;

public class ParticleManager : Singleton<ParticleManager>
{
    [SerializeField] Transform container;

    public ParticleSystem EmitParticles(ParticleSystem prefab, Vector2 origin)
    {
        var clone = Instantiate(prefab, container);
        clone.transform.position = origin;
        return clone;
    }

    public void EmitRewardCollectEffect(Reward reward, Vector2 origin, UnityAction onCollectExtension = null)
    {
        //onCollectExtension += () => AudioManager.Instance.PlaySound("collectreward", forceToPlay: true);
        if (GScene.CurScene() == Scene.Home && reward.type.ToCurrencyType() == Currency.Lives) LivesManager.Instance.FreezeTimer();
        EmitCollectEffect(
            reward.Icon(),
            reward.Text(),
            reward.OnCollect(onCollectExtension),
            origin,
            reward.Target(),
            0.5f);
    }

    public void EmitItemCollectEffect(ItemBehaviour itemInstance, int amount)
    {
        EmitCollectEffect(
            itemInstance.GetComponent<SpriteRenderer>().sprite,
            "",
            () =>
            {
                GoalManager.Instance.GoalDis(itemInstance.item.groupName).VisDecrease(amount);
                AudioManager.Instance.PlaySound("collect");
            },
            itemInstance.holder.transform.position,
            GoalManager.Instance.GoalDis(itemInstance.item.groupName).transform.position,
            0.5f);
    }

    void EmitCollectEffect(Sprite icon, string text, UnityAction onCollect, Vector2 start, Vector2 end, float dur)
    {
        CollectEffect clone = Instantiate(GCollectEffect.Effect(), container);
        clone.GetComponent<Canvas>().sortingLayerName = "CollectEffects";
        clone.GetComponent<Canvas>().sortingOrder = 0;
        clone.Emit(icon, text, onCollect, start, end, dur);
    }
}
