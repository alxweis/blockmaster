using UnityEngine;
using UnityEngine.UI;

public class SafeHeaderArea : MonoBehaviour
{
    RectTransform rt;

    void Awake()
    {
        Rect safeArea = GGenerics.SafeArea();

        float deltaY = Screen.height - safeArea.yMax;
        if (deltaY <= 0f) return;

        Scene curScene = GScene.CurScene();
        if (curScene == Scene.Home)
        {
            LayoutElement el = GetComponent<LayoutElement>();
            el.preferredHeight += deltaY;
        }
        else if(curScene == Scene.Level)
        {
            rt = GetComponent<RectTransform>();
            GetComponent<RectTransform>().sizeDelta = new Vector2(rt.sizeDelta.x, rt.sizeDelta.y + deltaY);
        }
    }
}
