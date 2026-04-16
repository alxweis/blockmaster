using UnityEngine;
using UnityEngine.UI;

public class SafeFooterArea : MonoBehaviour
{
    [SerializeField] HorizontalLayoutGroup layoutGroup;

    void Awake()
    {
        Rect safeArea = GGenerics.SafeArea();

        int padding = (int)(safeArea.yMin * 0.2f);
        layoutGroup.padding.left += padding;
        layoutGroup.padding.right += padding;
    }
}
