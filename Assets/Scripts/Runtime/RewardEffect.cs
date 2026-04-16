using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RewardEffect : MonoBehaviour
{
    /*public Image icon;
    public TextMeshProUGUI text;
    Reward reward;
    UnityAction onEnterTarget;

    public void Emit(Vector2 origin, Reward r, float dur, UnityAction onRewardEnterTarget = null)
    {
        InputManager.Instance.AddRunningAction();
        InputManager.Instance.Lock();

        reward = r;
        onEnterTarget = onRewardEnterTarget;
        StartCoroutine(EEmit(origin, r.Target(), dur));
    }
    public void Emit(Vector2 origin, Vector2 target, Reward r, float dur)
    {
        InputManager.Instance.AddRunningAction();
        InputManager.Instance.Lock();

        reward = r;
        StartCoroutine(EEmit(origin, target, dur));
    }

    IEnumerator EEmit(Vector2 origin, Vector2 target, float dur)
    {
        float t = 0f;
        float offset = Random.Range(-1.5f, 1.5f);
        float startDur = 0.2f;

        transform.position = origin;
        transform.DOPunchScale(Vector2.one * 0.25f, startDur);

        yield return new WaitForSeconds(startDur);

        while (t < dur)
        {
            t += Time.deltaTime;

            transform.position = GGenerics.BezierCurve(origin, target, offset, GGenerics.SmootherStep(t / dur));

            if(t < dur * 0.5f)
            {
                transform.localScale = Vector2.Lerp(Vector2.one, Vector2.one * 1.4f, GGenerics.SmootherStep(t / (dur * 0.5f)));
            }
            else
            {
                transform.localScale = Vector2.Lerp(Vector2.one * 1.4f, Vector2.one, GGenerics.SmootherStep((t - (dur * 0.5f)) / (dur * 0.5f)));
            }

            float endDur = 0.1f;
            if(t > dur - endDur)
            {
                transform.GetComponent<CanvasGroup>().alpha = Mathf.Lerp(1f, 0f, GGenerics.SmootherStep((t - (dur - endDur)) / endDur));
            }

            yield return null;
        }

        // Hide
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }

        if(onEnterTarget != null) onEnterTarget.Invoke();

        // Visual Count Up if Coin Reward
        var cds = GCurrency.AllCurrencyDisplays(Currency.Coins);
        if (reward.type == RewardType.Currency_Coins)
        {
            foreach (var i in cds)
            {
                i.CountUp(reward.amount);
            }
        }

        // Notification Mark
        *//*var nm = GReward.TargetNotifyMark(reward.type);
        if (nm != null) nm.Add(NotifyReason.ClickHere);*//*

        InputManager.Instance.RemoveRunningAction();
        if (transform.parent.childCount == 1)
        {
            InputManager.Instance.Unlock();
        }

        Destroy(gameObject);
    }*/
}
