using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShapeContainer : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerClickHandler
{
    [HideInInspector] public Transform shapeTransform;
    Sequence fallBackSeq, addSeq;
    bool active;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (IsBlocked())
        {
            return;
        }

        if (fallBackSeq != null)
        {
            fallBackSeq.Complete();
        }

        if (addSeq != null)
        {
            addSeq.Complete();
        }

        if (shapeTransform != null)
        {
            GameBoard.Instance.shape = shapeTransform.GetComponent<Shape>();
            GameBoard.Instance.shape.Select();
            AudioManager.Instance.PlaySound("select");

            OnDrag(eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (IsBlocked())
        {
            if (shapeTransform != null)
            {
                GameBoard.Instance.StopHighlight();
                FallBack();
            }
            return;
        }

        if (shapeTransform != null && GameBoard.Instance.shape != null)
        {
            if (LevelManager.Instance.state == LevelState.Running)
            {
                Vector2 pos = Camera.main.ScreenToWorldPoint(eventData.position);
                shapeTransform.position = new Vector2(pos.x, pos.y + BoardBounds.Instance.PlacingOffset());
                shapeTransform.localScale = Vector2.one * GameBoard.Instance.Size() * GConfig.Config().shapeToTileSizeMult;
                GameBoard.Instance.shape.Order(3);

                GameBoard.Instance.CheckForHittingTiles();
            }
            else
            {
                FallBack();
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (IsBlocked())
        {
            return;
        }

        if (shapeTransform != null)
        {
            if (GameBoard.Instance.highlightedTiles.Count > 0)
            {
                GameBoard.Instance.PlaceShape();
            }
            else
            {
                FallBack();
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (LevelBoosterManager.Instance.GetSelectedBooster() == SelectedLevelBooster.Dice)
        {
            ShapeBoard.Instance.NewShapes();
            GBooster.RemoveDice();
            LevelBooster b = LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Dice);
            GBooster.SetBoosterText(b.text,b.Amount());
            b.Set(false);
        }
    }

    void FallBack(bool snapping = false)
    {
        float dur = snapping ? 0f : GConfig.Config().lerpDuration;
        shapeTransform.GetComponent<Shape>().Deselect();
        shapeTransform.GetComponent<Shape>().Order(2);
        Vector2 shapeSize = ShapeBoard.Instance.ShapeSizeForContainer(shapeTransform.GetComponent<Shape>().id);

        fallBackSeq = DOTween.Sequence();
        fallBackSeq
            .Append(shapeTransform.DOLocalMove(Vector2.zero, dur))
            .Join(shapeTransform.DOScale(shapeSize, dur));

        fallBackSeq.OnComplete(() => {
            shapeTransform.GetComponent<Shape>().Order(1);
            if (shapeTransform.GetComponent<Shape>() == GameBoard.Instance.shape)
            {
                GameBoard.Instance.shape = null;
                GameBoard.Instance.hittingTile = null;
                ShapeBoard.Instance.Suggest();
            }
        });

        fallBackSeq.Play();
    }

    bool IsBlocked()
    {
        return LevelManager.Instance.IsShapeBoardInputBlocked() || !active || !InputManager.Instance.CanInput();
    }

    public bool AddShape(ShapeID shapeID)
    {
        if(LevelManager.Instance.state == LevelState.Over)
        {
            return false;
        }

        GameObject shapeClone = ShapeBoard.Instance.InstantiateShape(shapeID);
        shapeClone.transform.SetParent(transform);
        shapeClone.transform.localPosition = Vector2.zero;
        shapeTransform = shapeClone.transform;
        Vector2 shapeSize = shapeClone.transform.localScale;

        addSeq = DOTween.Sequence();

        addSeq
            .Append(shapeClone.transform.DOScale(shapeSize * GConfig.Config().shapeSizeMult, GConfig.Config().lerpDuration))
            .AppendInterval(GConfig.Config().lerpDuration)
            .Join(shapeClone.transform.DOScale(shapeSize, GConfig.Config().lerpDuration));

        addSeq.Play();

        return true;
    }

    public void Enable()
    {
        if(shapeTransform != null)
        {
            shapeTransform.GetComponent<Shape>().Enable();
        }
        active = true;
    }

    public void Disable()
    {
        if (shapeTransform != null)
        {
            shapeTransform.GetComponent<Shape>().Disable();
        }
        active = false;
    }

    public bool IsEnabled()
    {
        return active;
    }
}
