using UnityEngine;
using UnityEngine.Rendering;

public static class GFade
{
    public static void FadeIn(this SortingGroup sg)
    {
        if (sg.sortingLayerName == "FadeOut") return;

        Fade.Instance.Enable();

        sg.sortingLayerName = "FadeOut";
        sg.sortingOrder = Fade.Instance.FadedObjectsCount() + 1;
        sg.enabled = true;
    }
    public static void FadeOut(this SortingGroup sg)
    {
        if (sg.sortingLayerName != "FadeOut") return;

        Fade.Instance.Disable(() =>
        {
            sg.sortingLayerName = "Default";
            sg.sortingOrder = 0;
            sg.enabled = false;
        });
    }

    public static void FadeIn(this Canvas c)
    {
        if (c.sortingLayerName == "FadeOut") return;

        Fade.Instance.Enable();

        c.sortingLayerName = "FadeOut";
        c.sortingOrder = Fade.Instance.FadedObjectsCount() + 1;
    }
    public static void FadeOut(this Canvas c, string defaultLayer, int defaultOrder)
    {
        if (c.sortingLayerName != "FadeOut") return;

        Fade.Instance.Disable(() =>
        {
            c.sortingLayerName = defaultLayer;
            c.sortingOrder = defaultOrder;
        });
    }
}