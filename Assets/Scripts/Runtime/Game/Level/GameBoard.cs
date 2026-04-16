using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;

public class GameBoard : Singleton<GameBoard>, FadeBehaviour
{
    [SerializeField] Transform tilesContainer;
    [SerializeField] Transform outlineContainer;

    [HideInInspector] public List<Tile> grid;
    public Shape shape;
    public Transform hittingTile;

    [HideInInspector] public List<Tile> highlightedTiles;
    List<List<Tile>> completeLines;
    List<BlockTr> completingBlocks;
    int rows, columns, runningActions, matchSoundIndex, filledTiles;
    Pointer pointer;

    void Awake()
    {
        Init();
    }

    void Init()
    {
        InputManager.Instance.Lock();

        Level level = LevelManager.Instance.Level();
        rows = level.rows;
        columns = level.columns;

        //float fullSize = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).x * 2f / Mathf.Max(rows, columns);
        //float mult = GConfig.Config().screenWidthMult;
        //transform.localScale = Vector3.one * Mathf.Min(fullSize * mult, mult);

        Vector2 startPos = new Vector2(-(columns - 1), rows - 1) * 0.5f;
        GameObject prefab = GTile.TilePrefab();

        #region Outline Setup
        List<Vector2> outlinePositions = new List<Vector2>();
        GameObject outlinePrefab = Resources.Load<GameObject>("Outline");
        SpriteAtlas atlas = GOutline.GetOutlineAltas();
        Sprite midLeft = atlas.GetSprite("MiddleLeft"); //Resources.Load<Sprite>("Art/Outline/MiddleLeft");
        Sprite midRight = atlas.GetSprite("MiddleRight"); //Resources.Load<Sprite>("Art/Outline/MiddleRight");
        Sprite midBottom = atlas.GetSprite("MiddleBottom"); //Resources.Load<Sprite>("Art/Outline/MiddleBottom");
        Sprite midTop = atlas.GetSprite("MiddleTop"); //Resources.Load<Sprite>("Art/Outline/MiddleTop");
        Sprite topLeft = atlas.GetSprite("TopLeft"); //Resources.Load<Sprite>("Art/Outline/TopLeft");
        Sprite topRight = atlas.GetSprite("TopRight"); //Resources.Load<Sprite>("Art/Outline/TopRight");
        Sprite bottomLeft = atlas.GetSprite("BottomLeft"); //Resources.Load<Sprite>("Art/Outline/BottomLeft");
        Sprite bottomRight = atlas.GetSprite("BottomRight"); //Resources.Load<Sprite>("Art/Outline/BottomRight");
        #endregion

        grid = new List<Tile>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector2 pos = new Vector2(r, c);
                string itemName = level.tileDict[pos];
                if (itemName != "off")
                {
                    Vector2 boardPos = new Vector2(startPos.x + c, startPos.y - r);
                    var go = Instantiate(prefab, boardPos, Quaternion.identity);
                    go.transform.SetParent(tilesContainer, false);

                    Tile tile = go.GetComponent<Tile>();
                    if (!grid.Contains(tile))
                    {
                        grid.Add(tile);
                    }

                    #region Outline
                    foreach (Vector2 bp in EightNeighborBoardPositions(boardPos))
                    {
                        if (!outlinePositions.Contains(bp) && !IsTileAtBoardPos(bp, startPos, level))
                        {
                            outlinePositions.Add(bp);

                            var outline = Instantiate(outlinePrefab, bp, Quaternion.identity);
                            outline.transform.SetParent(outlineContainer, false);

                            List<Vector2> neighbors = EightNeighborBoardPositions(bp);
                            List<int> colorCode = new List<int>();

                            for (int i = 0; i < neighbors.Count; i++)
                            {
                                if(IsTileAtBoardPos(neighbors[i], startPos, level))
                                {
                                    colorCode.Add(i);
                                }
                            }
                            colorCode.Sort();

                            Sprite sprite = null;
                            string code = string.Join("", colorCode);

                            if (code != "")
                            {
                                if (code == "0")
                                {
                                    sprite = bottomRight;
                                }
                                else if (code == "2")
                                {
                                    sprite = bottomLeft;
                                }
                                else if (code == "5")
                                {
                                    sprite = topRight;
                                }
                                else if (code == "7")
                                {
                                    sprite = topLeft;
                                }
                                else if ("57".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("2EdgesTop"); //Resources.Load<Sprite>("Art/Outline/2EdgesTop");
                                }
                                else if ("02".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("2EdgesBottom"); //Resources.Load<Sprite>("Art/Outline/2EdgesBottom");
                                }
                                else if ("05".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("2EdgesRight"); //Resources.Load<Sprite>("Art/Outline/2EdgesRight");
                                }
                                else if ("27".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("2EdgesLeft"); //Resources.Load<Sprite>("Art/Outline/2EdgesLeft");
                                }
                                else if ("07".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("2EdgesDiagonalBottomRight"); //Resources.Load<Sprite>("Art/Outline/2EdgesDiagonalBottomRight");
                                }
                                else if ("25".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("2EdgesDiagonalBottomLeft"); //Resources.Load<Sprite>("Art/Outline/2EdgesDiagonalBottomLeft");
                                }
                                else if ("025".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("3EdgesBottomRight"); //Resources.Load<Sprite>("Art/Outline/3EdgesBottomRight");
                                }
                                else if ("027".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("3EdgesBottomLeft"); //Resources.Load<Sprite>("Art/Outline/3EdgesBottomLeft");
                                }
                                else if ("257".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("3EdgesTopLeft"); //Resources.Load<Sprite>("Art/Outline/3EdgesTopLeft");
                                }
                                else if ("057".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("3EdgesTopRight"); //Resources.Load<Sprite>("Art/Outline/3EdgesTopRight");
                                }
                                else if ("035".ContainsChars(code))
                                {
                                    sprite = midRight;
                                }
                                else if ("012".ContainsChars(code))
                                {
                                    sprite = midBottom;
                                }
                                else if ("247".ContainsChars(code))
                                {
                                    sprite = midLeft;
                                }
                                else if ("567".ContainsChars(code))
                                {
                                    sprite = midTop;
                                }
                                else if ("0257".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("Crossing"); //Resources.Load<Sprite>("Art/Outline/Crossing");
                                }
                                else if ("0567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitBottomLeft"); //Resources.Load<Sprite>("Art/Outline/ExitBottomLeft");
                                }
                                else if ("2567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitBottomRight"); //Resources.Load<Sprite>("Art/Outline/ExitBottomRight");
                                }
                                else if ("0345".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitLeftBottom"); //Resources.Load<Sprite>("Art/Outline/ExitLeftBottom");
                                }
                                else if ("0235".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitLeftTop"); //Resources.Load<Sprite>("Art/Outline/ExitLeftTop");
                                }
                                else if ("2457".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitRightBottom"); //Resources.Load<Sprite>("Art/Outline/ExitRightBottom");
                                }
                                else if ("0247".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitRightTop"); //Resources.Load<Sprite>("Art/Outline/ExitRightTop");
                                }
                                else if ("0125".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitTopLeft"); //Resources.Load<Sprite>("Art/Outline/ExitTopLeft");
                                }
                                else if ("0127".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitTopRight"); //Resources.Load<Sprite>("Art/Outline/ExitTopRight");
                                }
                                else if ("02567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitBottomMiddle"); //Resources.Load<Sprite>("Art/Outline/ExitBottomMiddle");
                                }
                                else if ("02357".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitLeftMiddle"); //Resources.Load<Sprite>("Art/Outline/ExitLeftMiddle");
                                }
                                else if ("02457".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitRightMiddle"); //Resources.Load<Sprite>("Art/Outline/ExitRightMiddle");
                                }
                                else if ("01257".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("ExitTopMiddle"); //Resources.Load<Sprite>("Art/Outline/ExitTopMiddle");
                                }
                                else if ("01235".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CornerBottomRight"); //Resources.Load<Sprite>("Art/Outline/CornerBottomRight");
                                }
                                else if ("01247".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CornerBottomLeft"); //Resources.Load<Sprite>("Art/Outline/CornerBottomLeft");
                                }
                                else if ("24567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CornerTopLeft"); //Resources.Load<Sprite>("Art/Outline/CornerTopLeft");
                                }
                                else if ("03567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CornerTopRight"); //Resources.Load<Sprite>("Art/Outline/CornerTopRight");
                                }
                                else if ("024567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CorridorLeftTop"); //Resources.Load<Sprite>("Art/Outline/CorridorLeftTop");
                                }
                                else if ("023567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CorridorRightTop"); //Resources.Load<Sprite>("Art/Outline/CorridorRightTop");
                                }
                                else if ("012357".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CorridorRightBottom"); //Resources.Load<Sprite>("Art/Outline/CorridorRightBottom");
                                }
                                else if ("012457".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("CorridorLeftBottom"); //Resources.Load<Sprite>("Art/Outline/CorridorLeftBottom");
                                }
                                else if ("023457".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("VerticalCorridor"); //Resources.Load<Sprite>("Art/Outline/VerticalCorridor");
                                }
                                else if ("012567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("HorizontalCorridor"); //Resources.Load<Sprite>("Art/Outline/HorizontalCorridor");
                                }
                                else if ("0234567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("DeadEndTop"); //Resources.Load<Sprite>("Art/Outline/DeadendTop");
                                }
                                else if ("0123567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("DeadEndRight"); //Resources.Load<Sprite>("Art/Outline/DeadendRight");
                                }
                                else if ("0123457".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("DeadEndBottom"); //Resources.Load<Sprite>("Art/Outline/DeadendBottom");
                                }
                                else if ("0124567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("DeadEndLeft"); //Resources.Load<Sprite>("Art/Outline/DeadendLeft");
                                }
                                else if ("01234567".ContainsChars(code))
                                {
                                    sprite = atlas.GetSprite("Hole"); //Resources.Load<Sprite>("Art/Outline/Hole");
                                }

                                if (sprite != null)
                                {
                                    outline.GetComponent<SpriteRenderer>().sprite = sprite;
                                }
                            }
                        }
                    }
                    #endregion

                    tile.pos = pos;
                    if(tile.state == TileState.Filled) filledTiles++;
                }
            }
        }

        foreach (Tile tile in grid)
        {
            tile.Init(level.tileDict.ItemNamesAtPos(tile.pos));
        }

        GoalManager.Instance.Init();

        StartCoroutine(WaitForStartGame());
    }

    IEnumerator WaitForStartGame()
    {
        yield return new WaitUntil(() => NoActionsRun());

        #region Check for unknown goals
        List<string> knownGoals = GTutorial.GetKnownGoalsList();
        bool hasUnknownGoal = false;

        var groups = GoalManager.Instance.AllGroups();
        groups.Reverse();

        foreach (var group in groups)
        {
            if (!knownGoals.Contains(group.name))
            {
                WindowManager.Instance.Activate("GoalIntro").GetComponent<GoalIntroduction>().Init(group);
                GTutorial.AddToKnownGoals(group.name);
                hasUnknownGoal = true;
            }
        }
        #endregion

        if (!hasUnknownGoal)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        StartCoroutine(CStartGame());
    }
    IEnumerator CStartGame()
    {
        if (LevelManager.Instance.state == LevelState.Running) yield break;
        LevelManager.Instance.state = LevelState.Running;

        yield return new WaitUntil(() => WindowManager.Instance.WindowCount() == 0);
        if (GTutorial.IsActive())
        {
            Tutorial();
        }
        else
        {
            ShapeBoard.Instance.Fill();
        }
    }

    List<Vector2> EightNeighborBoardPositions(Vector2 boardPos)
    {
        List<Vector2> neighbors = new List<Vector2>();

        neighbors.Add(new Vector2(boardPos.x - 1, boardPos.y + 1));
        neighbors.Add(new Vector2(boardPos.x, boardPos.y + 1));
        neighbors.Add(new Vector2(boardPos.x + 1, boardPos.y + 1));
        neighbors.Add(new Vector2(boardPos.x - 1, boardPos.y));
        neighbors.Add(new Vector2(boardPos.x + 1, boardPos.y));
        neighbors.Add(new Vector2(boardPos.x - 1, boardPos.y - 1));
        neighbors.Add(new Vector2(boardPos.x, boardPos.y - 1));
        neighbors.Add(new Vector2(boardPos.x + 1, boardPos.y - 1));

        return neighbors;
    }
    bool IsTileAtBoardPos(Vector2 boardPos, Vector2 startPos, Level level)
    {
        Vector2 pos = new Vector2(startPos.y - boardPos.y, boardPos.x - startPos.x);
        return pos.x >= 0 && pos.y >= 0 && pos.x < rows && pos.y < columns && level.tileDict.ContainsKey(pos) && level.tileDict[pos] != "off";
    }

    #region Tutorial
    void Tutorial()
    {
        StartCoroutine(ETutorial());
    }
    IEnumerator ETutorial()
    {
        InputManager.Instance.Unlock();

        float yGround = ShapeBoard.Instance.transform.localPosition.y;
        float yOffset = BoardBounds.Instance.PlacingOffset();
        int tutid = GTutorial.GetId();

        PauseButton.Instance.DisableButton();
        LevelBoosterManager.Instance.DisableBoosters();

        #region Match Tutorial
        if (tutid == 0)
        {
            yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

            pointer = Instantiate(Resources.Load<Pointer>("Prefabs/UI/Fade/Pointer"), new Vector2(0f, yGround), Quaternion.identity);
            pointer.Swipe(new Vector2(0f, yGround), new Vector2(0f, yGround + yOffset - 0.7f));

            Tutorial_0();
        }
        else if (tutid == 1)
        {
            yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

            pointer.Swipe(new Vector2(0f, yGround), new Vector2(0.4f, yGround + yOffset - 0.7f));

            Tutorial_1();
        }
        else if (tutid == 2)
        {
            yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

            pointer.Swipe(new Vector2(0f, yGround), new Vector2(0f, yGround + yOffset - 0.7f));

            Tutorial_2();
        }
        else if (tutid == 3)
        {
            yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

            Vector2 pointAtPos = GoalManager.Instance.GoalDis("match").transform.position;
            var mask = Fade.Instance.AddCircleMask(pointAtPos, 0.7f * Vector2.one);
            pointer = Instantiate(Resources.Load<Pointer>("Prefabs/UI/Fade/Pointer"), pointAtPos, Quaternion.identity);
            pointer.PointAt(pointAtPos);
            Fade.Instance.AddInfoContent("Good job!\nNow it's your turn...\n\nYou only have to make\n1 match to pass the level.", "Ok, let's go!",
                () =>
                {
                    Fade.Instance.RemoveMask(mask);
                    Destroy(pointer.gameObject);
                    pointer = null;
                    foreach (Tile tile in grid)
                    {
                        tile.state = TileState.Empty;
                    }

                    ShapeBoard.Instance.Fill();
                });
        }
        #endregion
        #region Woodbox Tutorial
        else if (tutid == 4)
        {
            yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

            pointer = Instantiate(Resources.Load<Pointer>("Prefabs/UI/Fade/Pointer"), new Vector2(0f, yGround), Quaternion.identity);
            pointer.Swipe(new Vector2(0f, yGround), new Vector2(-2.2f, yGround + yOffset - 2f));

            Tutorial_4();
        }
        else if (tutid == 5)
        {
            yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

            pointer.Swipe(new Vector2(0f, yGround), new Vector2(-2.2f, yGround + yOffset + 1.5f));

            Tutorial_5();
        }
        else if(tutid == 6)
        {
            yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

            Vector2 pointAtPos = GoalManager.Instance.GoalDis("woodbox").transform.position;
            var mask = Fade.Instance.AddCircleMask(pointAtPos, 0.7f * Vector2.one);
            pointer.PointAt(pointAtPos);
            Fade.Instance.AddInfoContent("This is the woodbox goal!\n\nDestroy the remaining wooden boxes by matching blocks in the same row or column!", "Ok, got it!",
                () =>
                {
                    Fade.Instance.RemoveMask(mask);
                    Destroy(pointer.gameObject);
                    pointer = null;

                    foreach (Tile tile in grid)
                    {
                        tile.state = tile.itemHolder.childCount == 0 ? TileState.Empty : TileState.Filled;
                    }

                    ShapeBoard.Instance.Fill();
                    GTutorial.Disable();
                });
        }
        #endregion
    }
    void Tutorial_0()
    {
        foreach (Tile tile in grid)
        {
            tile.state = TileState.Empty;

            Vector2 pos = tile.pos;
            if (pos.y >= 3 && pos.y <= 4 && pos.x != 4)
            {
                tile.AddItem("00-05");
            }
            if((pos.x != 4 && (pos.y != 3 || pos.y != 4)) || (pos.x == 4 && (pos.y < 3 || pos.y > 4)) && pos.y != 0)
            {
                tile.state = TileState.Filled;
            }
        }
        ShapeBoard.Instance.FillWithShape(new ShapeID(1, 0));
    }
    void Tutorial_1()
    {
        foreach (Tile tile in grid)
        {
            tile.state = TileState.Empty;

            Vector2 pos = tile.pos;
            if (pos.x >= 3 && pos.x <= 4 && pos.y != 4)
            {
                tile.AddItem("00-11");
            }
            if ((pos.y != 4 && (pos.x != 3 || pos.x != 4)) || (pos.y == 4 && (pos.x < 3 || pos.x > 4)) && pos.x != 0)
            {
                tile.state = TileState.Filled;
            }
        }
        ShapeBoard.Instance.FillWithShape(new ShapeID(2, 0));
    }
    void Tutorial_2()
    {
        foreach (Tile tile in grid)
        {
            tile.state = TileState.Empty;

            Vector2 pos = tile.pos;
            if ((pos.y >= 3 && pos.y <= 4) ^ (pos.x >= 3 && pos.x <= 4))
            {
                tile.AddItem("00-15");
            }
            if (pos.y < 3 || pos.y > 4)
            {
                tile.state = TileState.Filled;
            }
        }
        ShapeBoard.Instance.FillWithShape(new ShapeID(7, 0));
    }
    void Tutorial_4()
    {
        foreach (Tile tile in grid)
        {
            Vector2 pos = tile.pos;
            tile.state = (pos.y == 0 && pos.x >= 4) ? TileState.Empty : TileState.Filled;
            if(pos.x == pos.y)
            {
                tile.state = TileState.Empty;
            }
        }
        ShapeBoard.Instance.FillWithShape(new ShapeID(11, 0));
    }
    void Tutorial_5()
    {
        Tile(new Vector2(0f, 1f)).state = TileState.Empty;
        Tile(new Vector2(0f, 7f)).state = TileState.Empty;
        Tile(new Vector2(1f, 0f)).state = TileState.Empty;
        Tile(new Vector2(1f, 7f)).state = TileState.Empty;
        Tile(new Vector2(7f, 1f)).state = TileState.Empty;
        ShapeBoard.Instance.FillWithShape(new ShapeID(7, 0));
    }
    #endregion

    public Tile RandomEmptyTile()
    {
        List<Vector2> ids = new List<Vector2>();

        List<Tile> lastMoveTiles = LastMoveTilesWithShape(ShapeBoard.Instance.LastShape());
        if(lastMoveTiles == null)
        {
            lastMoveTiles = new List<Tile>();
        }

        foreach (Tile tile in grid)
        {
            if(tile.state == TileState.Empty && !lastMoveTiles.Contains(tile))
            {
                ids.Add(tile.pos);
            }
        }
        Vector2 r = ids[Random.Range(0, ids.Count)];
        return grid.Find(o => o.pos == r);
    }

    public float Size()
    {
        return transform.localScale.x;
    }

    public void CheckForHittingTiles()
    {
        RaycastHit2D hit = Physics2D.Raycast(shape.ControllPos(), Vector2.zero, 1f);

        if (hit.collider != null)
        {
            if (hittingTile == null || hit.collider.transform != hittingTile)
            {
                hittingTile = hit.collider.transform;
                CanPlaceShapeAtHittingTile();
            }
        }
        else
        {
            StopHighlight();
            hittingTile = null;
        }
    }

    public bool CanPlaceShapeAtHittingTile()
    {
        Tile tile = hittingTile.GetComponent<Tile>();

        StopHighlight();

        if (tile != null)
        {
            bool canPlace = true;
            foreach (BlockTr b in shape.blocks)
            {
                Tile checkingTile = Tile(tile, shape, b);

                if (checkingTile == null || checkingTile.state == TileState.Filled)
                {
                    highlightedTiles.Clear();
                    canPlace = false;
                    break;
                }
                else
                {
                    if (!highlightedTiles.Contains(checkingTile))
                    {
                        highlightedTiles.Add(checkingTile);
                    }
                }
            }

            if (canPlace)
            {
                Highlight();
            }

            return canPlace;
        }
        return false;
    }
    public bool CanPlaceShape(Shape shape)
    {
        if (shape != null)
        {
            foreach (Tile tile in grid)
            {
                if (tile.state != TileState.Filled)
                {
                    bool canPlace = CanPlaceShape(tile, shape);
                    if (canPlace)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
    public bool CanPlaceShape(Tile tile, Shape shape)
    {
        if (shape != null && tile != null)
        {
            List<BlockTr> blocks = shape.blocks == null ? shape.CreateBlockList() : shape.blocks;
            foreach (BlockTr b in blocks)
            {
                Tile checkingTile = Tile(tile, shape, b);

                if (checkingTile == null || checkingTile.state == TileState.Filled)
                {
                    return false;
                }
            }
            return true;
        }
        return false;
    }
    public bool CanPlaceShape(Tile tile, ShapeData data)
    {
        if (data != null && tile != null)
        {
            foreach (Vector2 pos in data.board.Keys)
            {
                if (data.board[pos])
                {
                    Vector2 checkTileOffsetPos = pos - data.startOff;
                    if(checkTileOffsetPos != Vector2.zero)
                    {
                        Tile checkingTile = Tile(tile.pos + checkTileOffsetPos);
                        if (checkingTile == null || checkingTile.state == TileState.Filled)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        return false;
    }

    void Highlight()
    {
        List<int> checkedRows = new List<int>();
        List<int> checkedColumns = new List<int>();
        completeLines = new List<List<Tile>>();
        completingBlocks = new List<BlockTr>();

        foreach (Tile t in highlightedTiles)
        {
            t.Highlight(shape.sprite);

            if (!checkedRows.Contains((int)t.pos.x))
            {
                checkedRows.Add((int)t.pos.x);
            }
            if (!checkedColumns.Contains((int)t.pos.y))
            {
                checkedColumns.Add((int)t.pos.y);
            }
        }

        foreach (int r in checkedRows)
        {
            List<Tile> line = Row(r);
            if (CanLineComplete(line))
            {
                completeLines.Add(line);
                foreach (Tile tile in line)
                {
                    if (highlightedTiles.Contains(tile))
                    {
                        BlockTr b = BlockTr(tile);
                        if (b != null)
                        {
                            completingBlocks.Add(b);
                            b.Highlight();
                        }
                    }
                    else
                    {
                        tile.ContentHighlight(shape.sprite);
                    }
                }
            }
        }
        foreach (int c in checkedColumns)
        {
            List<Tile> line = Column(c);
            if (CanLineComplete(line))
            {
                completeLines.Add(line);
                foreach (Tile tile in line)
                {
                    if (highlightedTiles.Contains(tile))
                    {
                        BlockTr b = BlockTr(tile);
                        if (b != null)
                        {
                            completingBlocks.Add(b);
                            b.Highlight();
                        }
                    }
                    else
                    {
                        tile.ContentHighlight(shape.sprite);
                    }
                }
            }
        }
    }
    public void StopHighlight()
    {
        foreach (Tile t in highlightedTiles)
        {
            t.StopHighlight();
        }
        highlightedTiles.Clear();

        if (completeLines != null)
        {
            foreach (List<Tile> l in completeLines)
            {
                foreach (Tile t in l)
                {
                    t.StopContentHighlight();
                }
            }
            completeLines.Clear();
        }

        if (completingBlocks != null)
        {
            foreach (BlockTr b in completingBlocks)
            {
                b.StopHighlight();
            }
            completingBlocks.Clear();
        }
    }
    public void Suggest(Shape shape)
    {
        StopHighlight();

        List<Tile> lastMoveTiles = LastMoveTilesWithShape(shape);
        if (lastMoveTiles != null)
        {
            foreach (Tile tile in lastMoveTiles)
            {
                highlightedTiles.Add(tile);
                tile.Suggest();
            }
        }
    }

    public void PlaceShape()
    {
        InputManager.Instance.Lock();

        shape.Order(2);
        List<Tile> tiles = completeLines.Tiles();
        for (int i = 0; i < highlightedTiles.Count; i++)
        {
            Tile t = highlightedTiles[i];
            Transform tr = shape.blocks[i].tr;
            tr.GetComponent<SortingGroup>().sortingLayerName = "Default";
            tr.GetComponent<SortingGroup>().sortingOrder = 2;
            shape.blocks[i].tr.GetComponent<ItemBehaviour>().holder = t;
            t.Fill(tr, tiles.Contains(t));
        }

        LevelManager.Instance.AddMove();
        AudioManager.Instance.PlaySound("place");

        OnPlaceShape();
    }

    void OnPlaceShape()
    {
        #region Handle Match goal
        GoalDisplay gd = GoalManager.Instance.GoalDis("match");
        if (gd != null && completeLines.Count > 0)
        {
            gd.Decrease(Mathf.Min(completeLines.Count, gd.GetGoalAmount()));
        }

        if (completeLines.Count > 0)
        {
            matchSoundIndex++;
            if (matchSoundIndex > 6) matchSoundIndex = 1;
            AudioManager.Instance.PlaySound("match_" + matchSoundIndex.ToString());
        }
        #endregion

        Color color = GShape.ShapeColor(shape);

        DestroyImmediate(shape.gameObject);
        shape = null;

        foreach (List<Tile> line in completeLines)
        {
            StartCoroutine(CHitLine(line, color));
        }

        if (completeLines.Count > 1)
        {
            transform.DOShakePosition(0.08f, 0.05f, 10);
        }

        #region Calculate filledTiles and call OnPlace() on all tiles
        int filledTilesCounter = 0;
        foreach (Tile tile in grid)
        {
            if(tile.state == TileState.Filled)
            {
                filledTilesCounter++;
            }
            tile.OnPlace();
        }
        filledTiles = filledTilesCounter;
        #endregion

        UpdateStatus();
    }

    void UpdateStatus(bool isSpecialScore = false, bool isFirstMoveAfterRevive = false)
    {
        if (LevelManager.Instance.state == LevelState.Over) return;

        #region Calculate Hitted Goals and Combos
        bool showMotivation = false;
        int comboAmount = 0;
        Dictionary<string, int> hittedGoals = new Dictionary<string, int>();
        foreach (var gd in GoalManager.Instance.GetGoalDisplays())
        {
            int amount = gd.GetDecreasedAmount();
            if (amount > 0)
            {
                hittedGoals.Add(gd.GetName(), amount);
            }
            gd.UpdateStatus();
        }
        foreach (var combo in hittedGoals)
        {
            if (combo.Value == 0) continue;
            ScoreType st = (combo.Value > 1 || isSpecialScore) ? ScoreType.Special : ScoreType.Normal;
            ScoreManager.Instance.AddScore(combo.Value, st);
            comboAmount += combo.Value;

            if (st == ScoreType.Special && comboAmount > 2) showMotivation = true;
        }
        hittedGoals.Clear();
        #endregion

        #region Tutorial
        int tutId = GTutorial.GetId();
        bool isTutorial = GTutorial.IsActive() && tutId != 3 && tutId != 6;

        if (isTutorial)
        {
            pointer.FadeOut();
        }
        #endregion

        if (showMotivation || isTutorial) BoardInfoPopUp.Instance.ShowMotivationText(isTutorial);

        float durScale = completeLines != null && completeLines.Count > 0 ? completeLines.Tiles().Count() / completeLines.Count : 1f;
        ScoreManager.Instance.UpdateProgressBar(Mathf.Max(GConfig.Config().breakingLineDuration * durScale, 0.1f));
        if (!isSpecialScore && !isFirstMoveAfterRevive) ParasiteManager.Instance.UpdateClusters();

        if (completeLines != null) completeLines.Clear();
        if (completingBlocks != null) completingBlocks.Clear();
        StopHighlight();

        if (GoalManager.Instance.IsWin())
        {
            Win();
        }
        else
        {
            if (isTutorial)
            {
                GTutorial.IncreaseId();
                Tutorial();
            }
            else
            {
                ShapeBoard.Instance.Fill();
            }
        }
    }

    IEnumerator CHitLine(List<Tile> line, Color color)
    {
        AddRunningAction();
        List<Tile> tiles_1 = new List<Tile>();
        List<Tile> tiles_2 = new List<Tile>();
        List<Tile> _highlightedTiles = new List<Tile>();
        Vector2 hitDir = Vector2.zero;

        foreach (Tile tile in line)
        {
            if (highlightedTiles.Contains(tile))
            {
                _highlightedTiles.Add(tile);
            }
        }

        int x = (int)_highlightedTiles[0].pos.x;
        int y = (int)_highlightedTiles[0].pos.y;
        foreach (Tile tile in line)
        {
            if (hitDir == Vector2.zero && tile.pos != _highlightedTiles[0].pos) hitDir = tile.pos.x != x ? Vector2.up : Vector2.left;

            if (tile.pos.x < x || tile.pos.y < y)
            {
                tiles_1.Add(tile); 
            }
            else if (!_highlightedTiles.Contains(tile))
            {
                tiles_2.Add(tile);
            }
        }
        tiles_1.Reverse();

        foreach (Tile tile in tiles_1)
        {
            tile.PreHit(-hitDir);
        }
        foreach (Tile tile in tiles_2)
        {
            tile.PreHit(hitDir);
        }

        foreach (Tile tile in _highlightedTiles)
        {
            tile.Hit(color, hitDir);
        }

        float dur = GConfig.Config().breakingLineDuration;
        for (int i = 0; i < Mathf.Max(tiles_1.Count, tiles_2.Count); i++)
        {
            yield return new WaitForSeconds(dur);
            if (i < tiles_1.Count)
            {
                tiles_1[i].VisHit(color, -hitDir);
            }
            if(i < tiles_2.Count)
            {
                tiles_2[i].VisHit(color, hitDir);
            }
        }
        RemoveRunningAction();
    }
    IEnumerator CHitLine(List<Tile> line, Vector2 pos, Color color)
    {
        AddRunningAction();
        List<Tile> tiles_1 = new List<Tile>();
        List<Tile> tiles_2 = new List<Tile>();
        Vector2 hitDir = Vector2.zero;

        int x = (int)pos.x;
        int y = (int)pos.y;
        foreach (Tile tile in line)
        {
            if (hitDir == Vector2.zero && tile.pos != pos) hitDir = tile.pos.x != x ? Vector2.up : Vector2.left;

            if (tile.pos.x < x || tile.pos.y < y)
            {
                tiles_1.Add(tile);
            }
            else
            {
                tiles_2.Add(tile);
            }
        }
        tiles_1.Reverse();

        foreach (Tile tile in tiles_1)
        {
            tile.PreHit(-hitDir);
        }
        foreach (Tile tile in tiles_2)
        {
            tile.PreHit(hitDir);
        }

        float dur = GConfig.Config().breakingLineDuration;
        for (int i = 0; i < Mathf.Max(tiles_1.Count, tiles_2.Count); i++)
        {
            yield return new WaitForSeconds(dur);
            if (i < tiles_1.Count)
            {
                tiles_1[i].VisHit(color, -hitDir);
            }
            if (i < tiles_2.Count)
            {
                tiles_2[i].VisHit(color, hitDir);
            }
        }
        RemoveRunningAction();
    }
    IEnumerator CHitLine(List<Tile> line, Vector2 pos, Color color, float iterDelay, float accPerIter, float delay)
    {
        AddRunningAction();
        List<Tile> tiles_1 = new List<Tile>();
        List<Tile> tiles_2 = new List<Tile>();
        Vector2 hitDir = Vector2.zero;

        int x = (int)pos.x;
        int y = (int)pos.y;
        foreach (Tile tile in line)
        {
            if (hitDir == Vector2.zero && tile.pos != pos) hitDir = tile.pos.x != x ? Vector2.up : Vector2.left;

            if (tile.pos.x < x || tile.pos.y < y)
            {
                tiles_1.Add(tile);
            }
            else
            {
                tiles_2.Add(tile);
            }
        }
        tiles_1.Reverse();

        foreach (Tile tile in tiles_1)
        {
            tile.PreHit(-hitDir);
        }
        foreach (Tile tile in tiles_2)
        {
            tile.PreHit(hitDir);
        }

        yield return new WaitForSeconds(delay);
        for (int i = 0; i < Mathf.Max(tiles_1.Count, tiles_2.Count); i++)
        {
            yield return new WaitForSeconds(iterDelay);
            iterDelay = Mathf.Max(iterDelay - accPerIter, 0f);
            if (i < tiles_1.Count)
            {
                tiles_1[i].VisHit(color, -hitDir);
            }
            if (i < tiles_2.Count)
            {
                tiles_2[i].VisHit(color, hitDir);
            }
        }
        RemoveRunningAction();
    }
    IEnumerator CDestroyPlacedTiles()
    {
        AddRunningAction();
        List<string> destroyGroups = new List<string>() { "block", "bomb" };
        List<Tile> placedTiles = TilesContainingGroup(destroyGroups);
        float deltaTime = 0.25f / placedTiles.Count;
        placedTiles.Shuffle();

        foreach (Tile tile in placedTiles)
        {
            tile.DestroyItemsByGroup(destroyGroups);
            yield return new WaitForSeconds(deltaTime);
        }
        RemoveRunningAction();
    }
    IEnumerator CDestroyField(List<Tile> field, Vector2 pos)
    {
        AddRunningAction();
        float rad = 1f;
        float dur = GConfig.Config().breakingLineDuration;
        Color color = GConfig.Config().blockColor;

        while (field.Count > 0)
        {
            foreach (Tile t in field.ToList())
            {
                float mag = (t.pos - pos).magnitude;
                if (mag <= rad)
                {
                    t.VisHit(color, Vector2.zero);
                    field.Remove(t);
                }
            }
            rad += 0.414f;
            yield return new WaitForSeconds(dur);
        }
        RemoveRunningAction();
    }

    public void BonbonBooster(Vector2 pos)
    {
        AudioManager.Instance.PlaySound("bonbon");
        GBooster.RemoveBonbon();
        StartCoroutine(CHitLine(Column((int)pos.y), pos, Color.red));
        StartCoroutine(CHitLine(Row((int)pos.x), pos, Color.red));
        UpdateStatus(true);
    }
    public void CrackerBooster(int size, Vector2 pos)
    {
        AudioManager.Instance.PlaySound("cracker");
        GBooster.RemoveCracker();
        List<Tile> field = new List<Tile>();

        for (int r = -size; r <= size; r++)
        {
            for (int c = -size; c <= size; c++)
            {
                Vector2 v = new Vector2(r, c);
                if (v != new Vector2(-size, -size) && v != new Vector2(-size, size) && v != new Vector2(size, -size) && v != new Vector2(size, size))
                {
                    Tile t = grid.Find(o => o.pos.x == pos.x + v.x && o.pos.y == pos.y + v.y);
                    if (t != null)
                    {
                        t.PreHit(Vector2.zero);
                        field.Add(t);
                    }
                }
            }
        }

        StartCoroutine(CDestroyField(field, pos));
        UpdateStatus(true);
    }
    public void CookieBooster(Vector2 pos)
    {
        AudioManager.Instance.PlaySound("cookie");
        GBooster.RemoveCookie();
        Color color = GConfig.Config().RandomBlockColor();
        for (int i = -1; i <= 1; i++)
        {
            StartCoroutine(CHitLine(Column((int)pos.y + i), new Vector2(pos.x, pos.y + i), color));
            StartCoroutine(CHitLine(Row((int)pos.x + i), new Vector2(pos.x + i, pos.y), color));
        }
        UpdateStatus(true);
    }

    public void HammerBooster(Vector2 pos)
    {
        StartCoroutine(CHammerBooster(pos));
    }
    IEnumerator CHammerBooster(Vector2 pos)
    {
        AddRunningAction();
        InputManager.Instance.Lock();

        LevelBooster b = LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Hammer);
        GBooster.SetBoosterText(b.text, b.Amount());
        b.Set(false);

        yield return new WaitForSeconds(Fade.Instance.GetFadeDuration());

        // Spawn Hammer
        Vector2 origin = new Vector2((1f - columns) * 0.5f + pos.y, (rows - 1f) * 0.5f - pos.x);
        Transform hammer = Instantiate(Resources.Load<Transform>("Prefabs/Booster/Hammer"), origin, Quaternion.identity);
        hammer.SetParent(tilesContainer, false);

        // Masking
        //SoftMask mask = Fade.Instance.AddCircleMask(hammer.position, Vector2.one);

        yield return new WaitForSeconds(0.4f);
        AudioManager.Instance.PlaySound("hammer");
        yield return new WaitForSeconds(0.1f);
        transform.DOPunchPosition(Vector3.up * 0.05f, 0.2f, 10);
        Tile tile = grid.Find(o => o.pos == pos);
        if (tile != null)
        {
            ParticleManager.Instance.EmitParticles(GParticles.HammerParticles(), tile.transform.position);
            tile.Hit(GConfig.Config().blockColor, Vector2.zero);
        }
        UpdateStatus(true);
        yield return new WaitForSeconds(0.6f);
        Destroy(hammer.gameObject);
        //Fade.Instance.RemoveMask(mask);
        InputManager.Instance.Unlock();
        RemoveRunningAction();
    }

    public void FlashBooster(Vector2 pos)
    {
        StartCoroutine(CFlashBooster(pos));
    }
    IEnumerator CFlashBooster(Vector2 pos)
    {
        AddRunningAction();
        InputManager.Instance.Lock();

        LevelBooster b = LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Flash);
        GBooster.SetBoosterText(b.text, b.Amount());
        b.Set(false);

        yield return new WaitForSeconds(Fade.Instance.GetFadeDuration());

        Transform flash = null;
        Sequence seq = DOTween.Sequence();
        seq
            .Append(transform.DOPunchPosition(Vector3.up * 0.07f, 0.5f, 10))
            .SetDelay(0.05f)
            .OnStart(() =>
            {
                List<Tile> line = Column((int)pos.y);
                StartCoroutine(CHitLine(line, line[0].pos, Color.clear, 0.01f, 0f, 0f));
                UpdateStatus(true);

                // Spawn Flash
                float screenHeight = Camera.main.ScreenToWorldPoint(new Vector2(0f, Screen.height)).y;
                flash = Instantiate(Resources.Load<Transform>("Prefabs/Booster/Flash"), new Vector2(0f, screenHeight), Quaternion.identity);
                flash.localScale = Vector2.one * screenHeight * 4f;
                flash.SetParent(tilesContainer, true);
                flash.transform.localPosition = new Vector2((1f - columns) * 0.5f + pos.y, flash.transform.localPosition.y);
                AudioManager.Instance.PlaySound("flash");

                // Masking
                //SoftMask mask = Fade.Instance.FlashMask(flash.position.x);
            })
            .OnComplete(() =>
            {
                Destroy(flash.gameObject);
                //Fade.Instance.RemoveMask(mask);
                InputManager.Instance.Unlock();
                RemoveRunningAction();
            });
        seq.Play();
    }

    public void RocketBooster(Vector2 pos)
    {
        StartCoroutine(CRocketBooster(pos));
    }
    IEnumerator CRocketBooster(Vector2 pos)
    {
        AddRunningAction();
        InputManager.Instance.Lock();

        LevelBooster b = LevelBoosterManager.Instance.GetBooster(SelectedLevelBooster.Rocket);
        GBooster.SetBoosterText(b.text, b.Amount());
        b.Set(false);

        yield return new WaitForSeconds(Fade.Instance.GetFadeDuration());

        List<Tile> line = Row((int)pos.x);
        StartCoroutine(CHitLine(line, line[0].pos, Color.clear, 0.035f, 0.0005f, 0.25f));
        UpdateStatus(true);

        // Spawn Rocket
        Transform rocket = Instantiate(Resources.Load<Transform>("Prefabs/Booster/Rocket"), new Vector2(Camera.main.ScreenToWorldPoint(Vector2.zero).x - 1f, 0f), Quaternion.identity);
        rocket.SetParent(tilesContainer, true);
        rocket.localScale = Vector2.one;
        rocket.transform.localPosition = new Vector2(rocket.transform.localPosition.x, (rows - 1f) * 0.5f - pos.x);
        AudioManager.Instance.PlaySound("rocket");

        // Masking
        //SoftMask mask = Fade.Instance.RocketMask(rocket.position.y);

        float t = 0f;
        float dur = 1f;
        float xs = rocket.transform.localPosition.x;
        float xe = -rocket.transform.localPosition.x;

        rocket.GetChild(0).DOShakePosition(dur, 0.02f, 20, 90, false, false);
        transform.DOPunchPosition(Vector3.right * 0.03f, dur * 1.5f, 20);

        while (t < dur)
        {
            t += Time.deltaTime;
            float x = Mathf.Lerp(xs, xe, GGenerics.SmootherStep(t / dur));
            rocket.transform.localPosition = new Vector2(x, rocket.transform.localPosition.y);
            yield return null;
        }

        Destroy(rocket.gameObject, dur);
        //Fade.Instance.RemoveMask(mask);
        InputManager.Instance.Unlock();
        RemoveRunningAction();
    }

    public List<Tile> TilesContainingGroup(List<string> groups)
    {
        List<Tile> placedTiles = new List<Tile>();

        foreach (Tile tile in grid)
        {
            foreach (var instance in tile.itemHolder.GetComponentsInChildren<ItemBehaviour>())
            {
                if (groups.Contains(instance.item.groupName))
                {
                    placedTiles.Add(tile);
                }
            }
        }

        return placedTiles;
    }
    public List<Tile> NeighborTiles(Tile tile)
    {
        List<Tile> tiles = new List<Tile>();
        int x = (int)tile.pos.x;
        int y = (int)tile.pos.y;
        Tile t1 = grid.Find(o => o.pos.x == x - 1 && o.pos.y == y);
        Tile t2 = grid.Find(o => o.pos.x == x + 1 && o.pos.y == y);
        Tile t3 = grid.Find(o => o.pos.x == x && o.pos.y == y - 1);
        Tile t4 = grid.Find(o => o.pos.x == x && o.pos.y == y + 1);
        tiles.AddRange(new List<Tile>() { t1, t2, t3, t4 });
        tiles.RemoveAll(o => o == null);
        return tiles;
    }
    public Vector2 MidPos(List<Tile> tiles)
    {
        Vector2 sum = Vector2.zero;
        foreach (Tile tile in tiles)
        {
            sum += tile.pos;
        }
        return sum / tiles.Count;
    }

    void Win()
    {
        StartCoroutine(CWin());
    }
    IEnumerator CWin()
    {
        LevelManager.Instance.state = LevelState.Over;
        LevelManager.Instance.levelExit = LevelExit.Win;
        yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

        AudioManager.Instance.PlaySound("win");

        SceneManagement.Instance.BlurMusic(true);
        WindowManager.Instance.Activate("LevelExitInfo");
        yield return new WaitForSeconds(1.45f);
        WindowManager.Instance.Activate("Win");
    }
    public void Loose(LevelExit reason)
    {
        StartCoroutine(CLoose(reason));
    }
    IEnumerator CLoose(LevelExit reason)
    {
        LevelManager.Instance.state = LevelState.Over;
        LevelManager.Instance.levelExit = reason;
        yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

        if (!GLive.InfiniteLives())
        {
            GLive.RemoveLive(1);
            LevelManager.Instance.UpdateHealthText();
        }

        AudioManager.Instance.PlaySound("loose");
        yield return new WaitForSeconds(0.2f);

        SceneManagement.Instance.BlurMusic(true);
        if (reason == LevelExit.Quit)
        {
            WindowManager.Instance.Activate("Loose");
        }
        else
        {
            WindowManager.Instance.Activate("LevelExitInfo");
            yield return new WaitForSeconds(1.3f);
            //string windowName = (!GLive.InfiniteLives() && GLive.Lives() == 0) ? "Loose" : "Revive";
            WindowManager.Instance.Activate("Revive");
        }
    }
    public void Revive()
    {
        StartCoroutine(CRevive());
    }
    IEnumerator CRevive()
    {
        LevelManager.Instance.state = LevelState.Running;
        LevelManager.Instance.levelExit = LevelExit.None;
        LevelManager.Instance.AddRevive();
        yield return new WaitUntil(() => NoActionsRun() && InputManager.Instance.NoActionsRun());

        AudioManager.Instance.PlaySound("revive");
        SceneManagement.Instance.BlurMusic(false);

        yield return new WaitForSeconds(0.2f);

        StartCoroutine(CDestroyPlacedTiles());
        UpdateStatus(isFirstMoveAfterRevive: true);
    }

    BlockTr BlockTr(Tile t)
    {
        Tile hit = hittingTile.GetComponent<Tile>();
        if(hit != null)
        {
            return shape.blocks.Find(o => o.x == t.pos.x - hit.pos.x + shape.startOff.x && o.y == t.pos.y - hit.pos.y + shape.startOff.y);
        }
        return null;
    }
    Tile Tile(Tile t, Shape s, BlockTr b)
    {
        return grid.Find(o => o.pos.x == t.pos.x + b.x + s.startOff.x && o.pos.y == t.pos.y + b.y - s.startOff.y);
    }
    Tile Tile(Vector2 pos)
    {
        return grid.Find(o => o.pos.x == pos.x && o.pos.y == pos.y);
        //return grid.Find(o => o.pos.x == t.pos.x + pos.x + d.startOff.x && o.pos.y == t.pos.y + pos.y - d.startOff.y);
    }

    public ShapeID[] PlacableShapeIDs()
    {
        List<ShapeID> shapeIDs = new List<ShapeID>();
        foreach (Tile tile in grid)
        {
            if (tile.state != TileState.Filled)
            {
                foreach (ShapeData data in ShapeBoard.Instance.shapeDatas)
                {
                    if (!shapeIDs.Contains(data.id) && CanPlaceShape(tile, data))
                    {
                        shapeIDs.Add(data.id);
                    }
                }
            }
        }
        return shapeIDs.ToArray();
    }

    List<Tile> Row(int r)
    {
        List<Tile> row = new List<Tile>();
        for (int c = 0; c < columns; c++)
        {
            Tile tile = grid.Find(o => o.pos.x == r && o.pos.y == c);
            if (tile != null)
            {
                row.Add(tile);
            }
        }
        return row;
    }
    List<Tile> Column(int c)
    {
        List<Tile> column = new List<Tile>();
        for (int r = 0; r < rows; r++)
        {
            Tile tile = grid.Find(o => o.pos.x == r && o.pos.y == c);
            if (tile != null)
            {
                column.Add(tile);
            }
        }
        return column;
    }
    bool CanLineComplete(List<Tile> line)
    {
        foreach (Tile tile in line)
        {
            if(tile.state != TileState.Filled && !highlightedTiles.Contains(tile))
            {
                return false;
            }
        }
        return true;
    }

    public List<Tile> LastMoveTilesWithShape(Shape shape)
    {
        if (shape == null) return null;

        bool isLastMove = false;
        List<Tile> lastMoveTiles = new List<Tile>();
        foreach (Tile tile in grid)
        {
            if (tile.state == TileState.Empty && CanPlaceShape(tile, shape))
            {
                if (!isLastMove)
                {
                    List<BlockTr> blocks = shape.blocks == null ? shape.CreateBlockList() : shape.blocks;
                    foreach (BlockTr b in blocks)
                    {
                        Tile checkingTile = Tile(tile, shape, b);
                        lastMoveTiles.Add(checkingTile);
                    }
                    isLastMove = true;
                }
                else
                {
                    return null;
                }
            }
        }

        return lastMoveTiles;
    }

    public float ChanceToFail()
    {
        if(grid == null || grid.Count == 0) return 0f;
        return (float)filledTiles / grid.Count;
    }

    public void AddRunningAction()
    {
        runningActions++;
    }
    public void RemoveRunningAction()
    {
        runningActions--;
    }
    public bool NoActionsRun()
    {
        return runningActions == 0;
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