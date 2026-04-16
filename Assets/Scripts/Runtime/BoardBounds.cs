using System;
using UnityEngine;

public class BoardBounds : Singleton<BoardBounds>
{
    [SerializeField] RectTransform UIHeader, UIFooter;
    [SerializeField] Canvas canvas;
    float minX, maxX, minYShapeboard, minY, maxY;
    int rows;
    Vector3 shapeBoardSize, gameBoardSize;
    Vector3 shapeBoardPos, gameBoardPos;

    void Awake()
    {
        Canvas.ForceUpdateCanvases();

        float sizeMult = GConfig.Config().sizeMult;
        float maxShapeboardWidth = GConfig.Config().maxShapeboardWidth;

        minY = Camera.main.ScreenToWorldPoint(UIFooter.sizeDelta * canvas.scaleFactor).y;
        float deltaY = Screen.height - GGenerics.SafeArea().yMax;
        maxY = Camera.main.ScreenToWorldPoint(new Vector2(0f, Screen.height) - (UIHeader.sizeDelta + deltaY * Vector2.up) * canvas.scaleFactor).y;
        minX = Camera.main.ScreenToWorldPoint(Vector2.zero).x;
        maxX = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, 0f)).x;

        #region ShapeBoard
        shapeBoardSize = new Vector3(1f, 1 / 3f) * Mathf.Min((maxX - minX) * 0.95f, maxShapeboardWidth);
        float wideScreenY = minY + shapeBoardSize.y * 0.5f + GConfig.Config().wideScreenShapeboardYOffset;
        float tightScreenY = Camera.main.ScreenToWorldPoint(new Vector2(0f, Screen.height * GConfig.Config().tightScreenShapeboardYViewportPos)).y;
        float shapeBoardY = GGenerics.IsWideScreen() ? wideScreenY : tightScreenY;
        shapeBoardPos = new Vector3(0f, shapeBoardY);

        ShapeBoard.Instance.transform.position = shapeBoardPos;
        ShapeBoard.Instance.GetComponent<SpriteRenderer>().size = shapeBoardSize;

        minYShapeboard = shapeBoardPos.y + shapeBoardSize.y * 0.5f;
        #endregion

        #region Gameboard
        Level level = LevelManager.Instance.Level();
        rows = level.rows;

        float w = (maxX - minX) / level.columns;
        float h = (maxY - minYShapeboard) / rows;
        gameBoardSize = Vector3.one * Mathf.Min(w, h) * sizeMult;
        gameBoardPos = new Vector3(0f, (maxY + minYShapeboard) * 0.5f);

        GameBoard.Instance.transform.position = gameBoardPos;
        GameBoard.Instance.transform.localScale = gameBoardSize;
        #endregion
    }

    public float ShapeboardContainerSize()
    {
        return shapeBoardSize.y;
    }

    public float PlacingOffset()
    {
        return gameBoardPos.y + ((rows - 1f) * 0.5f - (rows - GConfig.Config().rowOffsetToBoardBottom)) * gameBoardSize.y - shapeBoardPos.y;
    }
}
