using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CollectEffect : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI text;
    UnityAction onCollect;

    public void Emit(Sprite icon, string text, UnityAction onCollect, Vector2 start, Vector2 end, float dur)
    {
        this.icon.sprite = icon;
        this.text.text = text;
        this.onCollect = onCollect;
        StartCoroutine(CEmit(start, end, dur));
    }

    IEnumerator CEmit(Vector2 start, Vector2 end, float dur)
    {
        InputManager.Instance.AddRunningAction();

        float t = 0f;
        float offset = Random.Range(-1.5f, 1.5f);
        float startDur = 0.2f;

        transform.position = start;
        transform.DOPunchScale(Vector2.one * 0.25f, startDur);

        yield return new WaitForSeconds(startDur);

        while (t < dur)
        {
            t += Time.deltaTime;

            transform.position = GGenerics.BezierCurve(start, end, offset, GGenerics.SmootherStep(t / dur));

            if (t < dur * 0.5f)
            {
                transform.localScale = Vector2.Lerp(Vector2.one, Vector2.one * 1.4f, GGenerics.SmootherStep(t / (dur * 0.5f)));
            }
            else
            {
                transform.localScale = Vector2.Lerp(Vector2.one * 1.4f, Vector2.one, GGenerics.SmootherStep((t - (dur * 0.5f)) / (dur * 0.5f)));
            }

            float endDur = 0.1f;
            if (t > dur - endDur)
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

        if (onCollect != null) onCollect.Invoke();

        InputManager.Instance.RemoveRunningAction();

        DestroyImmediate(gameObject);
    }
}