using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class ShapeBoard : Singleton<ShapeBoard>, FadeBehaviour
{
    [SerializeField] ShapeContainer[] shapeContainers;
    public bool keepFilled;

    [HideInInspector] public List<ShapeData> shapeDatas;
    bool isAllEmpty;
    float size;
    List<string> itemsToAdd;

    void Start()
    {
        //size = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).x * 2f * GConfig.Config().screenWidthMult / 3f;
        //GetComponent<SpriteRenderer>().size = new Vector2(3f, 1f) * size;

        size = BoardBounds.Instance.ShapeboardContainerSize();

        for (int i = 0; i < 3; i++)
        {
            shapeContainers[i].transform.localPosition = new Vector2((i - 1) * size, 0f);
            shapeContainers[i].GetComponent<BoxCollider2D>().size = Vector2.one * size;
        }

        shapeDatas = LevelManager.Instance.GetShapeDataList().AllShapeData();

        itemsToAdd = new List<string>();
        #region Booster
        List<bool> booster = GBooster.StartBooster();
        int boosterCount = booster.Count(o => o == true);
        LevelManager.Instance.SetUsedStartBoosterAmount(boosterCount);
        if (booster != null && boosterCount > 0)
        {
            if (booster[0])
            {
                itemsToAdd.Add("superblockbooster");
            }
            if (booster[1])
            {
                itemsToAdd.Add("bombbooster");
            }
            if (booster[2])
            {
                itemsToAdd.Add("superbombbooster");
            }
        }
        #endregion
    }

    public GameObject InstantiateShape(ShapeID id)
    {
        ShapeData data = shapeDatas.FindData(id);
        Sprite sprite = GShape.GetBlockSprite(data.sprite.name);

        Object source = Resources.Load("Prefabs/Raws/Shape");

        GameObject shapeObj = (GameObject)Instantiate(source);
        shapeObj.name = id.ToString();

        Transform block = Resources.Load<Transform>("Prefabs/Items/Block");
        
        List<Vector2> positions = new List<Vector2>();
        for (int r = 0; r < data.rows; r++)
        {
            for (int c = 0; c < data.columns; c++)
            {
                Vector2 pos = new Vector2(r, c);
                if (data.board[pos]) positions.Add(pos);
            }
        }

        string itemToAdd = ItemsToAddDequeue();
        if(itemToAdd == "bomb") LevelManager.Instance.AddBomb();
        Vector2? itemPos = itemToAdd == null ? null : positions[Random.Range(0, positions.Count)];

        foreach (Vector2 pos in positions)
        {
            float r = pos.x;
            float c = pos.y;
            float x = (c - (data.columns - 1) * 0.5f);
            float y = ((data.rows - 1) * 0.5f - r);

            Transform clone;
            if(itemPos == null || pos != itemPos)
            {
                clone = Instantiate(block, shapeObj.transform.GetChild(0), false);
                clone.GetComponent<ItemBehaviour>().item = GItem.Item(shapeObj.name);
                clone.GetComponent<SpriteRenderer>().sprite = sprite;
                clone.name = "Block-" + r.ToString() + "-" + c.ToString();
            }
            else
            {
                Item item = GItem.Item(itemToAdd);
                clone = Instantiate(item.prefab.transform, shapeObj.transform.GetChild(0), false);
                clone.GetComponent<ItemBehaviour>().item = item;
                clone.GetComponent<ItemBehaviour>().lives = item.TotalLives();
                clone.GetComponent<ItemBehaviour>().holder = null;
                clone.name = itemToAdd.UppercaseFirst() +  "-" + r.ToString() + "-" + c.ToString();
            }

            clone.position = new Vector2(x, y);
        }

        Shape shape = shapeObj.GetComponent<Shape>();
        shape.id = data.id;
        shape.startOff = data.startOff;
        shape.sprite = data.sprite;

        shapeObj.transform.localScale = ShapeSizeForContainer(id);
        return shapeObj;
    }

    void AddBombToQueue()
    {
        if (itemsToAdd.Count >= 3 || !LevelManager.Instance.IsBombLevel()) return;

        for (int i = 0; i < 3 - itemsToAdd.Count; i++)
        {
            int bombAmountInQueue = itemsToAdd.FindAll(o => o == "bomb").Count;
            if (LevelManager.Instance.CanPlaceBomb(bombAmountInQueue))
            {
                itemsToAdd.Add("bomb");
            }
        }
    }
    string ItemsToAddDequeue()
    {
        if (itemsToAdd.Count == 0) return null;
        string itemName = itemsToAdd.Last();
        itemsToAdd.RemoveAt(itemsToAdd.Count - 1);
        return itemName;
    }

    public void Fill()
    {
        Fill("fill");
    }

    void Fill(string soundName)
    {
        AddBombToQueue();

        if (!keepFilled)
        {
            isAllEmpty = true;
            foreach (ShapeContainer shapeContainer in shapeContainers)
            {
                if (shapeContainer.transform.childCount > 0)
                {
                    isAllEmpty = false;
                    break;
                }
            }

            if (isAllEmpty)
            {
                AddShapes(soundName);
            }
        }
        else
        {
            AddShapes(soundName);
        }

        CheckStatus();
    }
    void AddShapes(string soundName)
    {
        List<ShapeID> shapeIDs = ShapeIDs(3);

        bool added = false;
        if (shapeIDs != null)
        {
            var containerIds = Enumerable.Range(0, 3).ToList();
            containerIds.Shuffle();
            foreach (int i in containerIds)
            {
                if (shapeContainers[i].transform.childCount == 0 && shapeContainers[i].AddShape(shapeIDs[i]) && !added)
                {
                    added = true;
                }
            }
            if (added) AudioManager.Instance.PlaySound(soundName);
        }
    }

    public void FillWithShape(ShapeID shapeID)
    {
        StartCoroutine(CFillWithShape(shapeID));
    }
    IEnumerator CFillWithShape(ShapeID shapeID)
    {
        yield return new WaitUntil(() => GameBoard.Instance.NoActionsRun());
        InputManager.Instance.Lock();
        shapeContainers[1].AddShape(shapeID);
        AudioManager.Instance.PlaySound("fill");
        CheckStatus();
    }

    void CheckStatus()
    {
        StartCoroutine(CCheckStatus());
    }
    IEnumerator CCheckStatus()
    {
        yield return new WaitUntil(() => GameBoard.Instance.NoActionsRun());
        if (LevelManager.Instance.state == LevelState.Over) yield break;

        bool canPlaceShape = false;
        foreach (ShapeContainer shapeContainer in shapeContainers)
        {
            if (shapeContainer.transform.childCount > 0)
            {
                if (GameBoard.Instance.CanPlaceShape(shapeContainer.transform.GetChild(0).GetComponent<Shape>()))
                {
                    canPlaceShape = true;
                    shapeContainer.Enable();
                }
                else
                {
                    shapeContainer.Disable();
                }
            }
        }

        if (!canPlaceShape)
        {
            GameBoard.Instance.Loose(LevelExit.OutOfMoves);
        }
        else
        {
            Suggest();
        }

        InputManager.Instance.Unlock();
    }

    public List<ShapeID> ShapeIDs(int amount, List<ShapeID> except = null)
    {
        if (except == null) except = new List<ShapeID>();
        var x = GameBoard.Instance.PlacableShapeIDs();
        var y = x.Except(except).ToArray();
        ShapeID[] placableShapeIDs = y.Length < amount ? x : y;

        if (placableShapeIDs.Length == 0) return null;

        List<ShapeID> shapeIDs = new List<ShapeID>();
        List<ShapeID> smallShapes = new List<ShapeID>();
        List<ShapeID> bigShapes = new List<ShapeID>();

        foreach (ShapeID id in placableShapeIDs)
        {
            ShapeData data = shapeDatas.FindData(id);
            if (data.size == ShapeSize.Small)
            {
                smallShapes.Add(id);
            }
            else
            {
                bigShapes.Add(id);
            }
        }

        float chanceToFail = GameBoard.Instance.ChanceToFail();
        bool willFail = LevelManager.Instance.forcedToFail;
        while (shapeIDs.Count < amount)
        {
            // chanceToFail > 0.35f && !willFail: zuf‰llig kleine Formen
            if ((chanceToFail > 0.35f && !willFail) || bigShapes.Count == 0)
            {
                ShapeID id = smallShapes[Random.Range(0, smallShapes.Count)];
                if(smallShapes.Count > 1) smallShapes.Remove(id);
                shapeIDs.Add(id);
            }
            else
            {
                // willFail == true: zuf‰llig aber groﬂe Formen bevorzugt
                // willFail == false: zuf‰llig aber min. eine kleine Form

                if (willFail ? (Random.value < 0.33f) : (Random.value < 0.5f || (shapeIDs.Count == amount - 1 && !shapeIDs.Intersect(smallShapes).Any())))
                {
                    ShapeID id = smallShapes[Random.Range(0, smallShapes.Count)];
                    if (smallShapes.Count > 1) smallShapes.Remove(id);
                    shapeIDs.Add(id);
                }
                else
                {
                    ShapeID id = bigShapes[Random.Range(0, bigShapes.Count)];
                    if (bigShapes.Count > 1) bigShapes.Remove(id);
                    shapeIDs.Add(id);
                }
            }
        }
        return shapeIDs;
    }

    public void Suggest()
    {
        GameBoard.Instance.StopHighlight();

        Shape lastShape = LastShape();
        if (lastShape != null)
        {
            GameBoard.Instance.Suggest(lastShape);
        }
    }

    public Vector2 ShapeSizeForContainer(ShapeID id)
    {
        ShapeData data = shapeDatas.FindData(id);
        return Vector2.one * Mathf.Min(0.9f * size / Mathf.Max(data.rows, data.columns), 0.35f);
    }

    public void NewShapes()
    {
        List<ShapeID> currentShapes = new List<ShapeID>();
        for (int i = 0; i < 3; i++)
        {
            ShapeContainer sc = shapeContainers[i];
            if (sc.shapeTransform == null) continue;
            string[] id = sc.shapeTransform.name.Split("-");
            int listId = id[0].TryParseInt();
            int shapeId = id[1].TryParseInt();
            currentShapes.Add(new ShapeID(shapeId, listId));
        }

        List<ShapeID> newShapes = ShapeIDs(3, currentShapes);
        if (newShapes == null) return;

        InputManager.Instance.Lock();
        
        for (int i = 0; i < 3; i++)
        {
            ShapeContainer sc = shapeContainers[i];
            if (sc.shapeTransform != null)
            {
                if(sc.ItemInstances().Exists(o => o.item.groupName == "bomb")) LevelManager.Instance.RemoveBomb();
                DestroyImmediate(sc.shapeTransform.gameObject);
            }
        }

        Fill("newshapes");
    }

    public Shape LastShape()
    {
        bool isLastShape = false;
        Shape lastShape = null;

        foreach (ShapeContainer shapeContainer in shapeContainers)
        {
            if (shapeContainer.IsEnabled())
            {
                if (shapeContainer.transform.childCount > 0)
                {
                    if (!isLastShape)
                    {
                        isLastShape = true;
                        lastShape = shapeContainer.transform.GetChild(0).GetComponent<Shape>();
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        return lastShape;
    }

    public void FadeIn()
    {
        GetComponent<SortingGroup>().FadeIn();
    }
    public void FadeOut()
    {
        GetComponent<SortingGroup>().FadeOut();
    }
}
