using System;
using TMPro;
using UnityEngine;

public class FadeInfo : MonoBehaviour
{
    public TextMeshProUGUI infoText, resumeText;
    public Action onClose;

    public void OnCloseButton()
    {
        if(onClose != null) onClose();
        Fade.Instance.RemoveContent(gameObject);
    }
}
