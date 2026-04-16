using UnityEngine;

public class SafeArea : Singleton<SafeArea>
{
    RectTransform rt;
    Rect safeArea;
    Vector2 minAnchor, maxAnchor;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        safeArea = Screen.safeArea;
        minAnchor = safeArea.position;
        maxAnchor = minAnchor + safeArea.size;

        minAnchor.x /= Screen.width;
        minAnchor.y /= Screen.height;

        maxAnchor.x /= Screen.width;
        maxAnchor.y /= Screen.height;

        rt.anchorMin = minAnchor;
        rt.anchorMax = maxAnchor;
    }

    public Rect GetSafeArea()
    {
        return safeArea;
    }
}