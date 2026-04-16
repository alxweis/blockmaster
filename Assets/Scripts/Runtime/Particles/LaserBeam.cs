using System.Collections;
using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    [SerializeField] Transform container;
    [SerializeField] SpriteRenderer rendererPrefab;
    [SerializeField] Sprite directed, blank;
    
    public void Play(Color color, Vector2 hitDir)
    {
        if(color == Color.clear) return;

        SpriteRenderer sr = Instantiate(rendererPrefab, container, false);

        if (hitDir == Vector2.zero)
        {
            sr.sprite = blank;
        }
        else
        {
            sr.sprite = directed;
            sr.transform.eulerAngles = (hitDir == Vector2.up || hitDir == Vector2.down) ? new Vector3(0f, 0f, 90f) : Vector3.zero;
        }
        sr.sortingOrder = container.childCount;
        sr.color = color;
        StartCoroutine(FadeAnimation(sr));
    }

    IEnumerator FadeAnimation(SpriteRenderer sr)
    {
        float dur = GConfig.Config().breakingLineDuration * 20f;
        float t = 0f;

        while (t < dur)
        {
            Color tmp = sr.color;
            tmp.a = 1f - t / dur;
            sr.color = tmp;
            t += Time.deltaTime;
            yield return null;
        }
        Destroy(sr.gameObject);
    }
}
