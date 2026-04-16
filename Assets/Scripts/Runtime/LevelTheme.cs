using UnityEngine;
using UnityEngine.UI;

public class LevelTheme : MonoBehaviour
{
    [SerializeField] Image header, star1, star2, star3, footer;
    [SerializeField] SpriteRenderer shapeboard;

    void Awake()
    {
        Color color = GConfig.Config().defaultThemeColor;
        header.color = color;
        star1.color = color;
        star2.color = color;
        star3.color = color;
        footer.color = color;
        shapeboard.color = color;
    }
}
