using UnityEngine;
using UnityEngine.UI;

public class HomeTheme : MonoBehaviour
{
    [SerializeField] Image header, footer;

    void Awake()
    {
        Color color = GConfig.Config().defaultThemeColor;
        header.color = color;
        footer.color = color;
    }
}
