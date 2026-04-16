using System.Collections;
using UnityEngine;

public class Ring : MonoBehaviour
{
    SpriteRenderer sr;
    Material mat;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        mat = sr.material;
    }

    public void Play(float sizeFactor = 1f)
    {
        sr.enabled = true;
        transform.localScale = Vector2.one * 2f * sizeFactor;
        StartCoroutine(Animation());
    }

    IEnumerator Animation()
    {
        float dur = GConfig.Config().breakingLineDuration * 20f;
        float t = 0f;
        float radius, alpha;

        while (t < dur)
        {
            t += Time.deltaTime;
            radius = Mathf.Lerp(0.2f, 0.35f, t / dur);
            mat.SetFloat("_Radius", radius);
            alpha = Mathf.Lerp(0.3f, 0f, t / dur);
            mat.SetFloat("_Alpha", alpha);
            yield return null;
        }
        sr.enabled = false;
    }
}
