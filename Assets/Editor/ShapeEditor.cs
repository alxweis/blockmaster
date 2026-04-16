using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class ShapeEditor : EditorWindow
{
    public static ShapeEditor Instance
    {
        get { return GetWindow<ShapeEditor>(); }
    }

    ShapeDataList[] shapeDataLists;
    ShapeDataList shapeDataList;
    List<ShapeData> shapeDatas;

    List<string> shapeDataListNames;

    int selectedShapeList;
    ShapeID id;
    int rows, columns;
    BoolTileDict board;
    Sprite sprite;

    bool exists, loaded, canBeSaved;
    GUIStyle headLine;
    Vector2 scrollPos;
    List<string> errors;

    [MenuItem("Window/ShapeEditor")]
    public static void Init()
    {
        var win = GetWindow<ShapeEditor>("Shape Editor");
        var icon = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/shape.png", typeof(Texture2D));
        win.titleContent = new GUIContent("Shape Editor", icon);
    }

    void Awake()
    {
        loaded = false;
    }

    void OnGUI()
    {
        canBeSaved = true;

        Lists();

        scrollPos = GUILayout.BeginScrollView(scrollPos, false, true, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        #region HeadlineStyle
        headLine = new GUIStyle();
        headLine.normal.textColor = Color.white;
        headLine.fontStyle = FontStyle.Bold;
        headLine.fontSize = 20;
        #endregion

        ShapeList();

        Name();

        Board();

        Sprite();

        SaveButton();

        ReloadButton();

        ShowListButton();

        ClearButton();

        DeleteButton();

        GUILayout.EndScrollView();
    }

    void LoadExistingShape()
    {
        ShapeData shape = shapeDatas.FindData(id);
        rows = shape.rows;
        columns = shape.columns;
        sprite = shape.sprite;
        board = new BoolTileDict(shape.board);
        // $$$ -> load variable from existing level (var = level.var)
    }

    bool IsMatching()
    {
        return shapeDatas.Exists(o =>
        o.id.shapeID == id.shapeID &&
        o.id.listID == id.listID &&
        o.rows == rows &&
        o.columns == columns &&
        ReferenceEquals(o.sprite, sprite) &&
        o.board.CompareTo(board));
        // $$$ -> check if level is equal to existing (o.var == var)
    }

    public void Reset(bool resetLocalId = true)
    {
        if (resetLocalId)
        {
            id.shapeID = NextLocalId();
        }
        rows = 0;
        columns = 0;
        sprite = null;
        board = new BoolTileDict();
        // $$$ -> set var to default value (var = 0)
    }

    ShapeData NewShapeData()
    {
        return new ShapeData(id, rows, columns, Size(), board, sprite);
    }

    #region Shape Editor
    void Lists()
    {
        shapeDataLists = GShape.ShapeDataLists();
        shapeDataListNames = new List<string>();
        for (int i = 0; i < shapeDataLists.Length; i++)
        {
            shapeDataListNames.Add(shapeDataLists[i].name);
        }

        if (board == null)
        {
            board = new BoolTileDict();
        }

        errors = new List<string>();
    }

    void ShapeList()
    {
        EditorGUILayout.LabelField("ShapeData List", headLine);
        GUILayout.Space(10);

        EditorGUI.BeginChangeCheck();
        selectedShapeList = EditorGUILayout.Popup("Select ShapeData List:", selectedShapeList, shapeDataListNames.ToArray());
        if (EditorGUI.EndChangeCheck())
        {
            id.shapeID = 0;
            loaded = false;
        }

        shapeDataList = shapeDataLists[selectedShapeList];
        shapeDatas = shapeDataList.shapeDatas;
        id.listID = shapeDataList.Id();

        GUILayout.Space(10);
    }

    void Name()
    {
        EditorGUILayout.LabelField("Name", headLine);
        GUIStyle levelTextStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            fontSize = 20
        };

        EditorGUILayout.LabelField(id.ToString(), levelTextStyle, GUILayout.Height(50));

        #region style
        GUIStyle style = new GUIStyle("button");
        style.fontSize = 10;
        style.normal.textColor = Color.white;
        style.fixedHeight = 30;
        #endregion

        EditorGUILayout.BeginHorizontal();

        GUI.enabled = id.shapeID > 0;
        if (GUILayout.Button("<<", style))
        {
            id.shapeID--;
            loaded = false;
            GUI.FocusControl(null);
        }
        GUI.enabled = id.shapeID < NextLocalId();
        if (GUILayout.Button("next", style))
        {
            id.shapeID = NextLocalId();
            loaded = false;
            GUI.FocusControl(null);
        }
        GUI.enabled = shapeDatas.Count > 0 && id.shapeID != Mathf.Max(shapeDatas.Count, shapeDatas.LastOrDefault().id.shapeID);
        if (GUILayout.Button(">>", style))
        {
            id.shapeID++;
            loaded = false;
            GUI.FocusControl(null);
        }
        GUI.enabled = true;
        exists = shapeDatas.ExistsData(id);
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("select..."))
        {
            SelectShapeDataPopup.Init(shapeDataList.name);
            GUI.FocusControl(null);
        }

        if (exists)
        {
            if (!loaded)
            {
                LoadExistingShape();
                loaded = true;
            }
        }
        else
        {
            if (!loaded)
            {
                Reset();
                loaded = true;
            }
        }

        GUILayout.Space(10);
    }

    void Board()
    {
        EditorGUILayout.LabelField("Board", headLine);
        GUILayout.Space(10);

        EditorGUI.BeginChangeCheck();
        rows = Mathf.Clamp(EditorGUILayout.IntField("Rows:", rows), 0, 8);
        columns = Mathf.Clamp(EditorGUILayout.IntField("Columns:", columns), 0, 8);
        if (EditorGUI.EndChangeCheck())
        {
            board = new BoolTileDict();
        }

        Assert(rows > 0 && columns > 0, "Select min. 1x1 shape size!");

        GUILayout.Space(10);

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.normal.background = Texture2D.grayTexture;
        style.onNormal.background = Texture2D.whiteTexture;

        int count = 0;
        if (board != null)
        {
            for (int r = 0; r < rows; r++)
            {
                EditorGUILayout.BeginHorizontal();
                for (int c = 0; c < columns; c++)
                {
                    Vector2Int key = new Vector2Int(r, c);
                    if (!board.ContainsKey(key))
                    {
                        board.Add(key, false);
                    }

                    board[key] = EditorGUILayout.Toggle(board[key], style, GUILayout.Width(50), GUILayout.Height(50));
                    if (board[key])
                    {
                        count++;
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        Assert(count > 0, "Select min. 1 box on board!");

        GUILayout.Space(10);
    }

    void Sprite()
    {
        EditorGUILayout.LabelField("Sprite", headLine);
        GUILayout.Space(10);

        sprite = (Sprite)EditorGUILayout.ObjectField("Sprite:", sprite, typeof(Sprite), false);
        Assert(sprite != null, "Sprite should not be null!");

        GUILayout.Space(10);
    }

    void SaveButton()
    {
        #region style
        GUIStyle style = new GUIStyle("button");
        style.fontSize = 20;
        style.normal.textColor = Color.white;
        style.fontStyle = FontStyle.Bold;
        style.fixedHeight = 50;
        #endregion

        Assert(!IsMatching(), "Shape is matching with existing!");
        DisplayErrors();

        GUI.enabled = canBeSaved;
        string saveButtonText = exists ? "update" : "create";

        if (GUILayout.Button(saveButtonText, style))
        {
            GUI.FocusControl(null);
            ShapeData newShapeData = NewShapeData();
            if (exists)
            {
                GShape.ShapeDataList(shapeDataList.name).shapeDatas[id.shapeID] = newShapeData;
            }
            else
            {
                GShape.ShapeDataList(shapeDataList.name).shapeDatas.Add(newShapeData);

                Item newItem = new Item(id.ToString(), Resources.Load<GameObject>("Prefabs/Items/Block"), "block", Vector2Int.one, sprite);
                GItem.ItemList().items.Add(newItem);
                GItem.ItemList().items.Sort(new ItemComparer());
                EditorUtility.SetDirty(GItem.ItemList());
            }
            GShape.ShapeDataList(shapeDataList.name).shapeDatas.Sort(new ShapeDataIndexComparer());
            float averageBlockSize = GShape.CalcAverageBlockSize(shapeDataList);
            float deviation = GShape.CalcDeviation(shapeDataList);
            GLog.LogSucces(saveButtonText + "d ShapeData " + id.ToString() +
                " - updated average block size: " + averageBlockSize.ToString("0.00") +
                " - updated deviation: " + deviation.ToString("0.00"));
            loaded = false;
            EditorUtility.SetDirty(shapeDataList);
        }
        GUI.enabled = true;
    }

    void ReloadButton()
    {
        EditorGUILayout.BeginHorizontal();
        #region style
        GUIStyle style = new GUIStyle("button");
        style.fontSize = 10;
        style.normal.textColor = Color.white;
        style.fixedHeight = 30;
        #endregion

        GUI.enabled = exists && !IsMatching();
        if (GUILayout.Button("reload", style))
        {
            GUI.FocusControl(null);
            loaded = false;
        }
        GUI.enabled = true;
    }

    void ShowListButton()
    {
        #region style
        GUIStyle style = new GUIStyle("button");
        style.fontSize = 10;
        style.normal.textColor = Color.white;
        style.fixedHeight = 30;
        #endregion

        if (GUILayout.Button("show list", style))
        {
            GUI.FocusControl(null);
            Selection.activeObject = shapeDataList;
        }
    }

    void ClearButton()
    {
        #region style
        GUIStyle style = new GUIStyle("button");
        style.fontSize = 10;
        style.normal.textColor = Color.white;
        style.fixedHeight = 30;
        #endregion

        if (GUILayout.Button("clear", style))
        {
            GUI.FocusControl(null);
            Reset(false);
        }
    }

    void DeleteButton()
    {
        #region style
        GUIStyle style = new GUIStyle("button");
        style.fontSize = 10;
        style.normal.textColor = Color.white;
        style.fixedHeight = 30;
        #endregion

        GUI.enabled = exists;
        if (GUILayout.Button("delete", style))
        {
            GUI.FocusControl(null);

            Delete(id);
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();
    }

    #region Help Functions
    public void Delete(ShapeID id)
    {
        GShape.ShapeDataList(shapeDataList.name).shapeDatas.Remove(shapeDatas.FindData(id));
        GShape.ShapeDataList(shapeDataList.name).shapeDatas.Sort(new ShapeDataIndexComparer());

        GItem.ItemList().items.Remove(GItem.Item(id.ToString()));
        GItem.ItemList().items.Sort(new ItemComparer());
        EditorUtility.SetDirty(GItem.ItemList());

        float averageBlockSize = GShape.CalcAverageBlockSize(shapeDataList);
        float deviation = GShape.CalcDeviation(shapeDataList);
        GLog.LogSucces("deleted ShapeData " + id.ToString() +
            " - updated average block size: " + averageBlockSize.ToString("0.00") +
            " - updated deviation: " + deviation.ToString("0.00"));
        Reset();
        EditorUtility.SetDirty(shapeDataList);
    }
    ShapeSize Size()
    {
        if (rows * columns > 4 || Mathf.Max(rows, columns) > 3)
        {
            return ShapeSize.Big;
        }
        return ShapeSize.Small;
    }

    int NextLocalId()
    {
        if (shapeDatas != null && shapeDatas.Count > 0)
        {
            for (int localId = 0; localId < shapeDatas.LastOrDefault().id.shapeID; localId++)
            {
                if (!shapeDatas.Exists(o => o.id.shapeID == localId))
                {
                    return localId;
                }
            }
            return shapeDatas.Count;
        }
        return 0;
    }
    public void LoadShape(int localId = -1)
    {
        Lists();
        id.shapeID = localId == -1 ? NextLocalId() : localId;
        loaded = false;
    }

    void Assert(bool assertion, string error)
    {
        if (assertion)
        {
            errors.Remove(error);
        }
        else
        {
            canBeSaved = false;
            errors.Add(error);
        }
    }
    void DisplayErrors()
    {
        if (errors.Count > 0)
        {
            #region error style
            GUIStyle errorStyle = new GUIStyle("box");
            errorStyle.fontSize = 15;
            errorStyle.normal.textColor = Color.red;
            errorStyle.fontStyle = FontStyle.Italic;
            errorStyle.stretchWidth = true;
            errorStyle.clipping = TextClipping.Overflow;
            errorStyle.fixedHeight = errors.Count * errorStyle.lineHeight;
            #endregion
            EditorGUILayout.LabelField(string.Join("\n", errors.ToArray()), errorStyle);
        }
    }
    #endregion
    #endregion
}

public class ShapeDataIndexComparer : IComparer<ShapeData>
{
    public int Compare(ShapeData a, ShapeData b)
    {
        int aNum = (a.id.listID.ToString() + a.id.shapeID.ToString()).TryParseInt();
        int bNum = (b.id.listID.ToString() + b.id.shapeID.ToString()).TryParseInt();
        return aNum.CompareTo(bNum);
    }
}

public class SelectShapeDataPopup : EditorWindow
{
    string shapeListName;
    ShapeDataList shapeList;
    List<ShapeData> shapes;

    int maxIds;
    int idsPerPage = 100;
    int currentPage;
    int maxPages;
    string[] pageNames;
    bool loaded;

    public static void Init(string shapeListName)
    {
        float width = 1034f;
        float height = 350f;

        SelectShapeDataPopup popUp = CreateInstance<SelectShapeDataPopup>();
        popUp.position = new Rect((1920f - width) * 0.5f, (1200f - height) * 0.5f, width, height);
        popUp.shapeListName = shapeListName;
        popUp.ShowPopup();
    }

    void OnGUI()
    {
        shapeList = Resources.Load<ShapeDataList>("ShapeData Lists/" + shapeListName);
        shapes = shapeList.shapeDatas;

        if (shapes == null || shapes.Count == 0)
        {
            GLog.LogError("no ShapeData found");
            Close();
            return;
        }

        maxIds = shapes.LastOrDefault().id.shapeID;

        maxPages = Mathf.Max(Mathf.CeilToInt((float)maxIds / idsPerPage), 1);

        if (!loaded)
        {
            pageNames = new string[maxPages];
            for (int i = 0; i < pageNames.Length; i++)
            {
                pageNames[i] = (i * idsPerPage).ToString() + "-" + Mathf.Min((i + 1) * idsPerPage, maxIds).ToString();
            }
            loaded = true;
        }

        switch (Event.current.type)
        {
            case EventType.KeyDown:
                {
                    if (Event.current.keyCode == KeyCode.Escape)
                    {
                        Close();
                    }
                    break;
                }
        }

        var btnStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 20
        };

        EditorGUILayout.BeginHorizontal();
        currentPage = GUILayout.SelectionGrid(currentPage, pageNames, pageNames.Length, btnStyle, GUILayout.Height(50f));
        EditorGUILayout.EndHorizontal();

        int shapeIndex = currentPage * idsPerPage;
        for (int i = 0; i < (int)(idsPerPage * 0.1f); i++)
        {
            EditorGUILayout.BeginHorizontal();
            for (int j = 0; j < 10; j++)
            {
                if (shapeIndex > maxIds)
                {
                    break;
                }

                GUIStyle levelButtonStyle = new GUIStyle(GUI.skin.button);
                if (!shapes.Exists(o => o.id.shapeID == shapeIndex))
                {
                    levelButtonStyle.normal.textColor = new Color(1f, 0.5f, 0.5f);
                }

                if (GUILayout.Button(shapeIndex.ToString(), levelButtonStyle, GUILayout.Width(100f), GUILayout.Height(20f)))
                {
                    ShapeEditor.Instance.LoadShape(shapeIndex);
                    Close();
                }
                shapeIndex++;
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}
