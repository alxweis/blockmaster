using Coffee.UISoftMask;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class Fade : Singleton<Fade>
{
    [SerializeField] CanvasGroup canvas;
    [SerializeField] Transform maskHolder, content;
    [SerializeField] SoftMask circleMask;
    [SerializeField] GraphicRaycaster gr;
    bool isFaded;
    float fadeDuration = 0.1f;

    public void Enable()
    {
        if (isFaded || FadedObjectsCount() > 0)
        {
            return;
        }

        DOTween.To(x => canvas.alpha = x, 0f, 1f, fadeDuration)
            .OnStart(() =>
            {
                InputManager.Instance.Lock();
                canvas.gameObject.SetActive(true);
            })
            .OnComplete(() =>
            {
                isFaded = true;
                InputManager.Instance.Unlock();
            });
    }
    public void Disable(Action onDisabled)
    {
        if (!isFaded)
        {
            return;
        }

        DOTween.To(x => canvas.alpha = x, canvas.alpha, 0f, fadeDuration)
            .OnStart(() =>
            {
                InputManager.Instance.Lock();
            })
            .OnComplete(() =>
            {
                if (onDisabled != null) onDisabled.Invoke(); 
                foreach (Transform child in content)
                {
                    DestroyImmediate(child.gameObject);
                }
                foreach (Transform child in maskHolder)
                {
                    DestroyImmediate(child.gameObject);
                }
                canvas.gameObject.SetActive(false);
                isFaded = false;
                InputManager.Instance.Unlock();
            });
    }
    public bool IsEnabled()
    {
        return isFaded;
    }

    public SoftMask AddMask(SoftMask prefab, Vector2 worldPos, Vector2 scale)
    {
        if (!isFaded)
        {
            Enable();
        }

        SoftMask clone = Instantiate(prefab, worldPos, Quaternion.identity);
        clone.transform.SetParent(maskHolder, true);
        clone.transform.localScale = scale;

        return clone;
    }
    public SoftMask AddCircleMask(Vector2 worldPos, Vector2 scale)
    {
        return AddMask(circleMask, worldPos, scale);
    }
    public void RemoveMask(SoftMask clone)
    {
        if (content.childCount == 0 && maskHolder.childCount == 1)
        {
            Disable(null);
        }
        else
        {
            DestroyImmediate(clone.gameObject);
        }
    }

    public GameObject AddContent(GameObject prefab, Vector2 worldPos)
    {
        if (!isFaded)
        {
            Enable();
        }

        Vector2 pos = (Vector2)Camera.main.WorldToScreenPoint(worldPos) - 0.5f * new Vector2(Screen.width, Screen.height);
        GameObject clone = Instantiate(prefab, pos, Quaternion.identity);
        clone.transform.SetParent(content, false);

        return clone;
    }
    public FadeInfo AddInfoContent(string infoText, string resumeText, Action onClose)
    {
        if (!isFaded)
        {
            Enable();
        }

        FadeInfo prefab = Resources.Load<FadeInfo>("Prefabs/UI/Fade/FadeInfo");
        FadeInfo clone = Instantiate(prefab, Vector2.zero, Quaternion.identity);
        clone.transform.SetParent(content, false);
        clone.infoText.text = infoText;
        clone.resumeText.text = resumeText;
        clone.onClose = onClose;

        return clone;
    }
    public void RemoveContent(GameObject clone)
    {
        if (maskHolder.childCount == 0 && content.childCount == 1)
        {
            Disable(null);
        }
        else
        {
            DestroyImmediate(clone);
        }
    }

    public Pointer GetPointer()
    {
        return content.GetComponentInChildren<Pointer>();
    }

    public float GetFadeDuration()
    {
        return fadeDuration;
    }

    public void MakeCanvasPermeable()
    {
        gr.blockingObjects = GraphicRaycaster.BlockingObjects.All;
    }
    public void MakeCanvasImpermeable()
    {
        gr.blockingObjects = GraphicRaycaster.BlockingObjects.None;
    }

    public int FadedObjectsCount()
    {
        return maskHolder.childCount + content.childCount + (isFaded ? 1 : 0);
    }
}