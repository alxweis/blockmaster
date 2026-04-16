using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Pointer : Singleton<Pointer>
{
    [SerializeField] Transform controller;
    [SerializeField] Shadow shadow;
    Animator anim;
    Sequence seq;
    float dragAngle = 20f;
    float defaultAngle = 30f;
    float defaultSizeMult = 1.2f;

    void Awake()
    {
        GetComponent<Canvas>().worldCamera = Camera.main;
        anim = controller.GetComponent<Animator>();
        FadeOut();
    }

    public void PointAt(Vector2 wpos)
    {
        StartCoroutine(EPointAt(wpos));
    }
    IEnumerator EPointAt(Vector2 wpos)
    {
        yield return new WaitForEndOfFrame();

        FadeIn();
        if (seq != null)
        {
            seq.Kill();
            seq = null;
        }

        SetState(PointerState.Default);
        controller.position = wpos;
        anim.SetTrigger("PointAt");
    }

    public void ClickAt(Vector2 wpos)
    {
        if (seq != null)
        {
            seq.Kill();
            seq = null;
        }

        FadeIn();
        SetState(PointerState.Default);
        controller.position = wpos;
        anim.SetTrigger("ClickAt");
    }

    public void MoveTo(Vector2 e, float dur)
    {
        FadeIn();
        SetState(PointerState.Default);
        StartCoroutine(EMoveTo(controller.position, e, dur));
    }
    IEnumerator EMoveTo(Vector2 s, Vector2 e, float dur)
    {
        if (seq != null)
        {
            seq.Kill();
            seq = null;
        }

        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            controller.position = GGenerics.BezierCurve(s, e, 100f * Random.Range(-1f, 1f), GGenerics.SmootherStep(t / dur));
            yield return null;
        }
    }

    public void Swipe(Vector2 s, Vector2 e)
    {
        StartCoroutine(ESwipe(s,e));
    }
    IEnumerator ESwipe(Vector2 s, Vector2 e)
    {
        yield return new WaitForEndOfFrame();

        FadeIn();
        if (seq != null)
        {
            seq.Kill();
            seq = null;
        }

        seq = DOTween.Sequence();
        seq
            .OnStart(() => {
                controller.position = s;
                SetState(PointerState.Drag);
            })
            .Append(controller.DOMove(e, 1f))
            .Append(controller.DOMove(s, 0.2f))
            .Join(controller.DORotate(Vector3.zero, 0.2f))
            .Join(controller.DOScale(Vector2.one * defaultSizeMult, 0.2f))
            .Append(controller.DORotate(Vector3.forward * dragAngle, 0.1f))
            .Join(controller.DOScale(Vector2.one, 0.1f))
            .SetLoops(-1, LoopType.Restart);

        seq.Play();
    }

    void SetState(PointerState ps)
    {
        switch (ps)
        {
            case PointerState.Default:
                shadow.effectDistance = new Vector2(-20f, 0f);
                controller.localScale = Vector2.one * defaultSizeMult;
                controller.eulerAngles = Vector3.forward * defaultAngle;
                break;
            case PointerState.Drag:
                shadow.effectDistance = new Vector2(-5f, 0f);
                controller.localScale = Vector2.one;
                controller.eulerAngles = Vector3.forward * dragAngle;
                break;
        }
    }

    public void FadeOut()
    {
        controller.GetComponent<CanvasGroup>().alpha = 0f;
    }
    void FadeIn()
    {
        controller.GetComponent<CanvasGroup>().alpha = 1f;
    }

    void OnDestroy()
    {
        seq.Kill(true);
    }
}

public enum PointerState
{
    Default,
    Drag
}