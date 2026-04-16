using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelBackground : MonoBehaviour
{
    Material mat;
    [SerializeField] float periodDuration;
    [SerializeField][Range(0, 360)] int angleOffset;
    float topH, topS, topV;
    float botH, botS, botV;

    void Start()
    {
        mat = GetComponent<Image>().material;

        Color.RGBToHSV(mat.GetColor("_ColorTop"), out topH, out topS, out topV);
        Color.RGBToHSV(mat.GetColor("_ColorBottom"), out botH, out botS, out botV);

        StartCoroutine(ColorGradient());
    }

    IEnumerator ColorGradient()
    {
        float t = Random.Range(0f, periodDuration);

        while (true)
        {
            while (t < periodDuration)
            {
                float hue = Mathf.Lerp(0f, 1f, t / periodDuration);
                mat.SetColor("_ColorTop", Color.HSVToRGB(hue, topS, topV));
                mat.SetColor("_ColorBottom", Color.HSVToRGB((hue * 360 + angleOffset) % 360 / 360, botS, botV));
                t += Time.deltaTime;
                yield return null;
            }
            t = 0f;
            yield return null;
        }

    }
}
