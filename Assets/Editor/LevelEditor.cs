using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public class LevelEditor : EditorWindow
{
    public static LevelEditor Instance
    {
        get { return GetWindow<LevelEditor>(); }
    }

    public int levelIndex;
    ShapeMode shapeMode;
    int rows, columns, selectedTool, selectedItem;
    
    bool[] groupToggles;
    ItemGroupDict groupDict;
    List<ItemGroup> groups;
    
    Dictionary<string, GUIContent> toolDict;

    List<Item> items;
    Dictionary<string, GUIContent> itemDict;

    TileDict tileDict;

    List<Level> levels;
    LevelList levelList;

    bool exists, canBeSaved, loaded, isMarking;
    Vector2 scrollPos, startMarkPos;
    GUIStyle headLine;
    List<string> errors;

    [MenuItem("Window/LevelEditor")]
    public static void Init()
    {
        var win = GetWindow<LevelEditor>("Level Editor");
        var icon = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/level.png", typeof(Texture2D));
        win.titleContent = new GUIContent("Level Editor", icon);
    }

    void OnGUI()
    {
        canBeSaved = true;
        scrollPos = GUILayout.BeginScrollView(scrollPos, false, true, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        Lists();

        #region HeadlineStyle
        headLine = new GUIStyle();
        headLine.normal.textColor = Color.white;
        headLine.fontStyle = FontStyle.Bold;
        headLine.fontSize = 20;
        #endregion

        Hotkeys();

        Index();

        ShapeMode();

        Goals();

        BoardEditor();

        SaveButton();

        ReloadButton();

        ShowAllButton();

        ClearButton();

        DeleteButton();

        GUILayout.EndScrollView();
    }

    void LoadExistingLevel()
    {
        Level level = SelectedLevel();
        shapeMode = level.shapeMode;
        groupDict = new ItemGroupDict(level.groupDict);
        #region GoalToggles
        for (int i = 0; i < groupToggles.Length; i++)
        {
            groupToggles[i] = groupDict.ContainsKey(groups[i].name);
        }
        #endregion
        rows = level.rows;
        columns = level.columns;
        tileDict = new TileDict(level.tileDict);
        // $$$ -> load variable from existing level (var = level.var)
    }

    bool IsMatching()
    {
        return levels.Exists(o =>
        o.index == levelIndex &&
        o.shapeMode == shapeMode &&
        o.groupDict.CompareTo(groupDict) &&
        o.rows == rows &&
        o.columns == columns &&
        o.tileDict.CompareTo(tileDict));
        // $$$ -> check if level is equal to existing (o.var == var)
    }

    public void Reset(bool selectNextLevel = true)
    {
        if (selectNextLevel)
        {
            levelIndex = NextLevel();
        }

        #region GoalToggles
        if (groupToggles != null && groupToggles.Length > 0)
        {
            for (int i = 0; i < groupToggles.Length; i++)
            {
                groupToggles[i] = false;
            }
        }
        #endregion
        groupDict = null;
        tileDict = null;
        shapeMode = global::ShapeMode.Classic;
        rows = 0;
        columns = 0;
        selectedTool = 0;
        selectedItem = 0;
        scrollPos = Vector2.zero;
        // $$$ -> set var to default value (var = 0)
        GUI.FocusControl(null);
    }

    Level NewLevel()
    {
        return new Level(levelIndex, shapeMode, ItemGroupDict(), rows, columns, tileDict);
        // $$$ -> creates new level (var)
    }

    #region Level Editor
    void Lists()
    {
        groups = GItemGroup.GroupList().groups;
        items = GItem.ItemList().items;

        levelList = GLevel.LevelList();
        levels = levelList.levels;

        if (groupToggles == null || groupToggles.Length != groups.Count)
        {
            groupToggles = new bool[groups.Count];
        }
        if (groupDict == null)
        {
            groupDict = new ItemGroupDict();
        }

        itemDict = new Dictionary<string, GUIContent>();
        for (int i = 0; i < items.Count; i++)
        {
            if (GItemGroup.Group(items[i].groupName).isPlaceable)
            {
                if (items[i].groupName == "hidden") continue;
                else if (items[i].groupName == "none")
                {
                    AddToItemDict(items[i]);
                }
                else
                {
                    for (int j = 0; j < groupToggles.Length; j++)
                    {
                        if (groupToggles[j])
                        {
                            if (groups[j].name == items[i].groupName)
                            {
                                AddToItemDict(items[i]);
                            }
                        }
                    }
                }
            }
        }

        if (tileDict == null)
        {
            tileDict = new TileDict();
        }

        if (toolDict == null)
        {
            toolDict = new Dictionary<string, GUIContent>();
        }
        if (!toolDict.ContainsKey("pen"))
        {
            toolDict.Add("pen", new GUIContent((Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/pen.png", typeof(Texture2D)), "pen [F1]"));
        }
        if (!toolDict.ContainsKey("marker"))
        {
            toolDict.Add("marker", new GUIContent((Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/marker.png", typeof(Texture2D)), "marker [F2]"));
        }
        if (!toolDict.ContainsKey("floodfill"))
        {
            toolDict.Add("floodfill", new GUIContent((Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/floodfill.png", typeof(Texture2D)), "floodfill [F3]"));
        }

        errors = new List<string>();
    }

    void Hotkeys()
    {
        switch (Event.current.type)
        {
            case EventType.KeyDown:
                {
                    if (Event.current.keyCode == KeyCode.F1)
                    {
                        selectedTool = 0;
                        Repaint();
                    }
                    if (Event.current.keyCode == KeyCode.F2)
                    {
                        selectedTool = 1;
                        Repaint();
                    }
                    if (Event.current.keyCode == KeyCode.F3)
                    {
                        selectedTool = 2;
                        Repaint();
                    }
                    if(Event.current.keyCode == KeyCode.F4)
                    {
                        TotalClean();
                    }
                    if (Event.current.keyCode == KeyCode.Escape)
                    {
                        if (isMarking)
                        {
                            selectedTool = 0;
                            Repaint();
                        }
                    }
                    break;
                }
        }
    }

    void Index()
    {
        EditorGUILayout.LabelField("Index", headLine);
        GUIStyle levelTextStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            fontSize = 20
        };
        EditorGUI.BeginChangeCheck();
        levelIndex = Mathf.Max(levelIndex, 1);
        EditorGUILayout.LabelField(levelIndex.ToString(), levelTextStyle);
        if (EditorGUI.EndChangeCheck())
        {
            loaded = false;
        }
        GUILayout.Space(5);

        EditorGUILayout.BeginHorizontal();

        GUI.enabled = levelIndex > 1;
        if (GUILayout.Button("<<"))
        {
            levelIndex--;
            loaded = false;
            GUI.FocusControl(null);
        }
        GUI.enabled = levelIndex < NextLevel();
        if (GUILayout.Button("next"))
        {
            levelIndex = NextLevel();
            loaded = false;
            GUI.FocusControl(null);
        }
        GUI.enabled = levelIndex <= levels.Count;
        if (GUILayout.Button(">>"))
        {
            levelIndex++;
            loaded = false;
            GUI.FocusControl(null);
        }
        GUI.enabled = true;

        exists = levels.Exists(o => o.index == levelIndex);

        EditorGUILayout.EndHorizontal();

        if(GUILayout.Button("select..."))
        {
            SelectLevelPopup.Init();
            GUI.FocusControl(null);
        }

        if (exists)
        {
            if (!loaded)
            {
                LoadExistingLevel();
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

    void ShapeMode()
    {
        EditorGUILayout.LabelField("Shape Mode", headLine);
        GUILayout.Space(5);

        shapeMode = (ShapeMode)EditorGUILayout.EnumPopup("Select Mode:", shapeMode);

        if (GUILayout.Button("+", GUILayout.Width(20), GUILayout.Height(20)))
        {
            ShapeEditor.Init();
        }

        GUILayout.Space(10);
    }

    void Goals()
    {
        EditorGUILayout.LabelField("Item Groups", headLine);
        GUILayout.Space(5);

        int groupAmount = 0;
        bool containsGoalGroup = false;
        if (groupToggles != null && groupToggles.Length > 0)
        {
            for (int i = 0; i < groupToggles.Length; i++)
            {
                if (groups[i].name != "none" && groups[i].name != "hidden" && (groups[i].isGoal || groups[i].isPlaceable))
                {
                    GUILayout.BeginHorizontal();

                    groupToggles[i] = EditorGUILayout.Toggle(groups[i].name, groupToggles[i]);

                    if (groupDict != null)
                    {
                        bool groupInDict = groupDict.ContainsKey(groups[i].name);
                        if (groupToggles[i])
                        {
                            if (!groupInDict)
                            {
                                groupDict.Add(groups[i].name, 0);
                            }

                            GUI.enabled = groups[i].IsCustomGoalAmount();
                            string prefix = groups[i].isGoal ? "Goal" : "Placed";
                            if (groups[i].isGoal) containsGoalGroup = true;
                            groupDict[groups[i].name] = Mathf.Max(EditorGUILayout.IntField(prefix + " Amount:", groupDict[groups[i].name]), 0);
                            GUI.enabled = true;

                            Assert(groupDict[groups[i].name] > 0,
                                groups[i].name + " amount should not be 0!");

                            GUILayout.Space(5);
                            groupAmount++;
                        }
                        else
                        {
                            if (groupInDict)
                            {
                                groupDict.Remove(groups[i].name);
                                RemoveAllItemsOfGroup(groups[i].name);
                                selectedItem = Mathf.Clamp(selectedItem, 0, itemDict.Count - 1);
                            }
                        }
                    }
                    GUILayout.EndHorizontal();
                }
            }
        }

        selectedItem = Mathf.Clamp(selectedItem, 0, itemDict.Count - 1);

        Assert(groupAmount >= 1 && groupAmount <= 3, "Select min. 1 and max. 3 groups!");
        Assert(containsGoalGroup, "Select min. 1 group that is a goal!");

        if (GUILayout.Button("+", GUILayout.Width(20), GUILayout.Height(20)))
        {
            ItemGroupEditor.Init();
        }

        GUILayout.Space(10);
    }

    void BoardEditor()
    {
        EditorGUILayout.LabelField("Board Editor", headLine);
        GUILayout.Space(5);

        EditorGUI.BeginChangeCheck();
        rows = Mathf.Clamp(EditorGUILayout.IntField("Rows:", rows), 0, 10);
        columns = Mathf.Clamp(EditorGUILayout.IntField("Columns:", columns), 0, 10);
        if (EditorGUI.EndChangeCheck())
        {
            tileDict = new TileDict();
        }

        Assert(rows >= 2 && columns >= 2, "Select min. 2x2 board size!");

        GUILayout.Space(10);

        GUILayout.BeginHorizontal();
        if (toolDict != null && toolDict.Count > 0)
        {
            selectedTool = GUILayout.SelectionGrid(selectedTool, toolDict.Values.ToArray(), toolDict.Count, GUILayout.Width(toolDict.Count * 50), GUILayout.Height(50));
        }
        if (GUILayout.Button(new GUIContent((Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/totalClean.png", typeof(Texture2D)), "total clean [F4]"), GUILayout.Width(50), GUILayout.Height(50)))
        {
            TotalClean();
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10);

        GUILayout.BeginHorizontal();
        if (itemDict != null && itemDict.Count > 0)
        {
            int xCount = 10;
            int x = Mathf.Min(itemDict.Count, xCount);
            int y = itemDict.Count > xCount ? Mathf.CeilToInt((float)itemDict.Count / xCount) : 1;
            selectedItem = GUILayout.SelectionGrid(selectedItem, itemDict.Values.ToArray(), x, GUILayout.Width(x * 50), GUILayout.Height(y * 50));
        }
        GUILayout.EndHorizontal();

        if (GUILayout.Button("+", GUILayout.Width(20), GUILayout.Height(20)))
        {
            ItemEditor.Init();
        }

        GUILayout.Space(10);

        GUIStyle tileStyle = new GUIStyle("box");
        tileStyle.normal.background = Texture2D.grayTexture;

        for (int i = 0; i < groupToggles.Length; i++)
        {
            if (groupToggles[i] && groups[i].isPlaceable && !groups[i].IsCustomGoalAmount())
            {
                groupDict[groups[i].name] = 0;
            }
        }

        if (itemDict != null && tileDict != null)
        {
            for (int r = 0; r < rows; r++)
            {
                GUILayout.BeginHorizontal();
                for (int c = 0; c < columns; c++)
                {
                    Vector2 pos = new Vector2(r, c);
                    string toolName = toolDict.ToArray()[selectedTool].Key;
                    string itemName = itemDict.ToArray()[selectedItem].Key;
                    List<Item> itemAtPos = GetItemsAtPos(pos);

                    if (!tileDict.ContainsKey(pos))
                    {
                        tileDict.Add(pos, "");
                    }

                    if (isMarking && pos.y == startMarkPos.y && pos.x == startMarkPos.x)
                    {
                        tileStyle.normal.background = Texture2D.whiteTexture;
                    }
                    else
                    {
                        #region TileAction Color Selection
                        Color color = Color.gray;
                        TileAction action = GetTileAction(pos, itemName);
                        if (action == TileAction.Add)
                        {
                            color = Color.green;
                        }
                        else if(action == TileAction.Remove)
                        {
                            color = Color.red;
                        }
                        else if(action == TileAction.Substitute)
                        {
                            color = Color.yellow;
                        }
                        #endregion
                        tileStyle.normal.background = GGenerics.ColorTex2D(color * 0.7f);
                    }

                    #region Find GUIContent
                    GUIContent con;
                    if (itemAtPos != null && itemAtPos.Count > 0)
                    {
                        if (itemAtPos.Count == 1)
                        {
                            con = new GUIContent(GItem.Item(tileDict[pos]).icon.Tex2D(), tileDict[pos]);
                        }
                        else
                        {
                            #region Render overlapping Icons
                            RenderTexture renderTexture = RenderTexture.GetTemporary(50, 50);
                            var material = (Material)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/OverlapTex.mat", typeof(Material));
                            var items = GetItemsAtPos(pos);
                            items.Reverse();

                            Texture2D texture = new Texture2D(50, 50);
                            material.SetTexture("_Tex1", items[0].icon.Tex2D());
                            material.SetTexture("_Tex2", items[1].icon.Tex2D());
                            Graphics.Blit(null, renderTexture, material);
                            RenderTexture.active = renderTexture;
                            texture.ReadPixels(new Rect(Vector2.zero, Vector2.one * 50), 0, 0);
                            texture.Apply();
                            RenderTexture.active = null;
                            RenderTexture.ReleaseTemporary(renderTexture);

                            for (int i = 2; i < items.Count; i++)
                            {
                                material.SetTexture("_Tex1", texture);
                                material.SetTexture("_Tex2", items[i].icon.Tex2D());
                                Graphics.Blit(null, renderTexture, material);
                                RenderTexture.active = renderTexture;
                                texture.ReadPixels(new Rect(Vector2.zero, Vector2.one * 50), 0, 0);
                                texture.Apply();
                                RenderTexture.active = null;
                                RenderTexture.ReleaseTemporary(renderTexture);
                            }
                            #endregion
                            con = new GUIContent(texture, tileDict[pos]);
                        }
                    }
                    else
                    {
                        con = new GUIContent("");
                    }
                    #endregion

                    if (GUILayout.Button(con, tileStyle, GUILayout.Width(50), GUILayout.Height(50)))
                    {
                        GUI.FocusControl(null);

                        if (toolName == "marker")
                        {
                            isMarking = !isMarking;
                            if (isMarking)
                            {
                                startMarkPos = pos;
                            }
                            else
                            {
                                AreaFill(startMarkPos, pos, itemName);
                            }
                        }
                        else if (toolName == "floodfill")
                        {
                            FloodFill(pos);
                        }
                        else
                        {
                            PlaceItem(pos, itemName);
                        }
                    }

                    for (int i = 0; i < groupToggles.Length; i++)
                    {
                        if (groupToggles[i] && groups[i].isPlaceable && !groups[i].IsCustomGoalAmount())
                        {
                            int amount = GoalAmountAtPos(groups[i].name, pos);
                            if (amount > 0)
                            {
                                groupDict[groups[i].name] += amount;
                            }
                        }
                    }
                }
                GUILayout.EndHorizontal();
            }
        }

        GUILayout.Space(10);
    }

    void TotalClean()
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                RemoveAllItemsAtPos(new Vector2(r, c));
            }
        }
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

        Assert(!IsMatching(), "Level is matching with existing!");
        FormCheck();
        DisplayErrors();

        GUI.enabled = canBeSaved;
        string saveButtonText = exists ? "update" : "create";

        if (GUILayout.Button(saveButtonText + " LEVEL " + levelIndex.ToString(), style))
        {
            Level newLevel = NewLevel();
            if (exists)
            {
                GLevel.LevelList().levels[levelIndex - 1] = newLevel;
            }
            else
            {
                GLevel.LevelList().levels.Add(newLevel);
            }
            GLevel.LevelList().levels.Sort(new LevelComparer());

            GLog.LogSucces(saveButtonText + "d level " + levelIndex);
            loaded = false;
            EditorUtility.SetDirty(levelList);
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

    void ShowAllButton()
    {
        #region style
        GUIStyle style = new GUIStyle("button");
        style.fontSize = 10;
        style.normal.textColor = Color.white;
        style.fixedHeight = 30;
        #endregion

        if (GUILayout.Button("show all", style))
        {
            GUI.FocusControl(null);
            Selection.activeObject = levelList;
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

            Delete(levelIndex);
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();
    }

    #region Help Functions
    public void Delete(int levelIndex)
    {
        GLevel.LevelList().levels.Remove(GetLevel(levelIndex));
        GLevel.LevelList().levels.Sort(new LevelComparer());

        GLog.LogSucces("deleted level " + levelIndex);
        Reset();
        EditorUtility.SetDirty(levelList);
    }

    Level SelectedLevel()
    {
        return GetLevel(levelIndex);
    }
    Level GetLevel(int level)
    {
        return levels.Find(o => o.index == level);
    }

    ItemGroupDict ItemGroupDict()
    {
        ItemGroupDict dict = new ItemGroupDict();
        if (groupToggles != null && groupToggles.Length > 0)
        {
            for (int i = 0; i < groupToggles.Length; i++)
            {
                if (groupToggles[i])
                {
                    string groupName = groups[i].name;
                    if (groupName != "none")
                    {
                        if (!dict.ContainsKey(groupName))
                        {
                            dict.Add(groupName, groupDict[groupName]);
                        }
                        else
                        {
                            dict[groupName] = groupDict[groupName];
                        }
                    }
                }
            }
            var _dict = dict.ToList();
            _dict.Sort(new ItemGroupDictKeyComparer());
            dict.CopyFrom(_dict.ToDictionary(o => o.Key, o => o.Value));
        }
        return dict;
    }

    void AreaFill(Vector2 start, Vector2 end, string itemName)
    {
        for (int r = (int)Mathf.Min(start.x, end.x); r < Mathf.Max(start.x, end.x) + 1; r++)
        {
            for (int c = (int)Mathf.Min(start.y, end.y); c < Mathf.Max(start.y, end.y) + 1; c++)
            {
                Vector2 pos = new Vector2(r, c);
                PlaceItem(pos, itemName);
            }
        }
    }

    void FloodFill(Vector2 pos)
    {
        string primerItemName = tileDict[pos];
        string fillItemName = itemDict.ToArray()[selectedItem].Key;

        FillNeighbors(pos, primerItemName, fillItemName);
    }
    void FillNeighbors(Vector2 pos, string primerItemName, string fillItemName)
    {
        if (!tileDict.ContainsKey(pos))
        {
            return;
        }

        List<Vector2> ps = new List<Vector2>() { new Vector2(pos.x, pos.y) };

        var item = GItem.Item(fillItemName);
        int x = item.size.x;
        int y = item.size.y;
        Vector2 p1 = new Vector2(pos.x - x, pos.y);
        Vector2 p2 = new Vector2(pos.x + x, pos.y);
        Vector2 p3 = new Vector2(pos.x, pos.y - y);
        Vector2 p4 = new Vector2(pos.x, pos.y + y);

        if (tileDict.ContainsKey(p1))
        {
            ps.Add(p1);
        }
        if (tileDict.ContainsKey(p2))
        {
            ps.Add(p2);
        }
        if (tileDict.ContainsKey(p3))
        {
            ps.Add(p3);
        }
        if (tileDict.ContainsKey(p4))
        {
            ps.Add(p4);
        }

        for (int i = 0; i < ps.Count; i++)
        {
            if (tileDict[ps[i]] != fillItemName && tileDict[ps[i]] == primerItemName)
            {
                PlaceItem(ps[i], fillItemName);
                if (i > 0)
                {
                    FillNeighbors(ps[i], primerItemName, fillItemName);
                }
            }
        }
    }

    TileAction GetTileAction(Vector2 pos, string itemNameToPlace)
    {
        Item itemToPlace = GItem.Item(itemNameToPlace);
        List<Item> itemsAtPos = GetItemsAtPos(pos);
        TileAction action = TileAction.None;

        #region None
        if (!tileDict.ContainsKey(pos) || tileDict[pos] == "placeholder")
        {
            return action;
        }

        bool isNonPlacableTile = false;
        for (int x = 0; x < itemToPlace.size.x; x++)
        {
            for (int y = 0; y < itemToPlace.size.y; y++)
            {
                Vector2 offset = new Vector2(x, y);
                if (offset == Vector2.zero) continue;
                string items;
                tileDict.TryGetValue(pos + offset, out items);
                Vector2 p = pos + offset;
                if (p.x >= rows || p.y >= columns || items != "")
                {
                    isNonPlacableTile = true;
                    action = TileAction.None;
                }
            }
        }
        #endregion

        #region Substitute
        bool shieldCollision = itemToPlace.Group().isShield && itemsAtPos.Exists(o => o.Group().isShield == true);
        if ((tileDict[pos] != itemNameToPlace || shieldCollision) && tileDict[pos] != "")
        {
            action = TileAction.Substitute;
        }
        #endregion

        #region Add
        if (!shieldCollision && itemNameToPlace != "clear" && tileDict[pos] != "off" && !isNonPlacableTile)
        {
            if (tileDict[pos] == "")
            {
                action = TileAction.Add;
            }
            else if (itemNameToPlace != "off" && !itemsAtPos.Contains(itemToPlace))
            {
                if (itemToPlace.Group().forceToFilled)
                {
                    bool itemsContainsForceToFill = false;
                    foreach (Item item in itemsAtPos)
                    {
                        if (item.Group().forceToFilled)
                        {
                            itemsContainsForceToFill = true;
                            break;
                        }
                    }

                    if (!itemsContainsForceToFill && !itemToPlace.Group().isUnbreakable && itemsAtPos.First().size == itemToPlace.size)
                    {
                        action = TileAction.Add;
                    }
                }
                else
                {
                    int itemContainsForceToFill = 0;
                    foreach (Item item in itemsAtPos)
                    {
                        if (item.Group().forceToFilled)
                        {
                            itemContainsForceToFill++;
                            if (itemContainsForceToFill > 1)
                            {
                                break;
                            }
                        }
                    }

                    if (itemContainsForceToFill < 2 && !itemsAtPos.Exists(o => o.Group().isUnbreakable) && itemsAtPos.First().size == itemToPlace.size)
                    {
                        action = TileAction.Add;
                    }
                }
            }
        }
        #endregion

        #region Remove
        if ((itemNameToPlace == "clear" && tileDict[pos] != "") || tileDict[pos] == itemNameToPlace)
        {
            action = TileAction.Remove;
        }
        #endregion

        return action;
    }

    void PlaceItem(Vector2 pos, string itemName)
    {
        TileAction action = GetTileAction(pos, itemName);

        if (action == TileAction.Add)
        {
            AddItemAtPos(itemName, pos);
        }
        else if (action == TileAction.Substitute)
        {
            RemoveAllItemsAtPos(pos);
            AddItemAtPos(itemName, pos);
        }
        else if (action == TileAction.Remove)
        {
            RemoveAllItemsAtPos(pos);
        }
    }

    void AddToItemDict(Item item)
    {
        itemDict.Add(item.name, new GUIContent(item.icon.Tex2D(), item.name));
    }
    int GoalAmountAtPos(string groupName, Vector2 pos)
    {
        var items = GetItemsAtPos(pos);
        int amount = 0;
        foreach (var item in items)
        {
            if (item != null && item.groupName == groupName)
            {
                amount += item.TotalLives();
            }
        }
        return amount;
    }

    void AddItemAtPos(string itemName, Vector2 pos)
    {
        tileDict.AddItemAtPos(itemName, pos);
    }
    void RemoveItemAtPos(string itemName, Vector2 pos)
    {
        tileDict.RemoveItemAtPos(itemName, pos);
    }

    void RemoveAllItemsOfGroup(string groupName)
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector2 pos = new Vector2(r, c);
                foreach (Item item in GetItemsAtPos(pos))
                {
                    if (item.groupName == groupName)
                    {
                        RemoveItemAtPos(item.name, pos);
                    }
                }
            }
        }
    }
    void RemoveAllItemsByName(string itemName)
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector2 pos = new Vector2(r, c);
                foreach (string name in GetItemNamesAtPos(pos))
                {
                    RemoveItemAtPos(name, pos);
                }
            }
        }
    }
    void RemoveAllItemsAtPos(Vector2 pos)
    {
        tileDict.RemoveAllItemsAtPos(pos);
    }

    List<Item> GetItemsAtPos(Vector2 pos)
    {
        return tileDict.GetItemsAtPos(pos);
    }
    List<string> GetItemNamesAtPos(Vector2 pos)
    {
        return tileDict.GetItemNamesAtPos(pos);
    }
    void SetItemNamesAtPos(List<string> itemNames, Vector2 pos)
    {
        tileDict.SetItemNamesAtPos(itemNames, pos);
    }
    void SetItemNamesAtPos(List<Item> items, Vector2 pos)
    {
        tileDict.SetItemNamesAtPos(items, pos);
    }

    int NextLevel()
    {
        if (levels != null && levels.Count > 0)
        {
            for (int index = 1; index < levels.LastOrDefault().index; index++)
            {
                if (!levels.Exists(o => o.index == index))
                {
                    return index;
                }
            }
            return levels.Count + 1;
        }
        return 1;
    }
    public void LoadLevelIndex(int index = -1)
    {
        Lists();
        levelIndex = index == -1 ? NextLevel() : index;
        loaded = false;
    }

    public static void UpdateItemGroup(string oldGroupName, string newGroupName)
    {
        var levelList = GLevel.LevelList();
        var levels = levelList.levels;
        foreach (var level in levels)
        {
            var clone = new ItemGroupDict(level.groupDict);
            foreach (var kvp in clone)
            {
                if(kvp.Key == oldGroupName)
                {
                    int value = level.groupDict[oldGroupName];
                    level.groupDict.Remove(oldGroupName);
                    level.groupDict[newGroupName] = value;
                }
            }
            var _dict = level.groupDict.ToList();
            _dict.Sort(new ItemGroupDictKeyComparer());
            level.groupDict.CopyFrom(_dict.ToDictionary(o => o.Key, o => o.Value));
        }
        EditorUtility.SetDirty(levelList);
    }
    public static void UpdateItem(string oldItemName, Item newItem)
    {
        var levelList = GLevel.LevelList();
        var levels = levelList.levels;
        foreach (var level in levels)
        {
            for (int r = 0; r < level.rows; r++)
            {
                for (int c = 0; c < level.columns; c++)
                {
                    Vector2 pos = new Vector2(r, c);
                    if(level.tileDict[pos].Contains(oldItemName))
                    {
                        level.tileDict.SubstitudeItemAtPos(oldItemName, newItem, pos);
                    }
                }
            }
        }
        EditorUtility.SetDirty(levelList);
    }
    public static void RemoveItemFromLevels(string itemName, List<Level> levels = null)
    {
        var levelList = GLevel.LevelList();
        var _levels = levels == null ? levelList.levels : levels;
        foreach (var level in _levels)
        {
            if (level.groupDict.Count == 1)
            {
                GLog.LogError("Can't remove " + itemName
                + " from level " + level.index.ToString()
                + " because it is the only item used!");
                continue;
            }
            
            for (int r = 0; r < level.rows; r++)
            {
                for (int c = 0; c < level.columns; c++)
                {
                    Vector2 pos = new Vector2(r, c);
                    level.tileDict.RemoveItemAtPos(itemName, pos);
                }
            }
            level.groupDict.Remove(GItem.Item(itemName).groupName);
        }
        EditorUtility.SetDirty(levelList);
    }

    void FormCheck()
    {
        bool basicCheck = groupDict != null &&
            tileDict != null &&
            tileDict.Count == rows * columns &&
            levelIndex - 1 >= 0 &&
            levelIndex - 1 <= levels.Count;
        Assert(basicCheck, "something is not correct!");
        if (!basicCheck) return;

        #region Check Group Dict
        // Build custom groupDict from tileDict and compare
        bool checkGroupDict = true;
        ItemGroupDict _groupDict = new ItemGroupDict();
        foreach (var kvp in tileDict)
        {
            foreach (var item in GetItemsAtPos(kvp.Key))
            {
                string groupName = item.groupName;
                int totalLives = item.TotalLives();
                if (!_groupDict.ContainsKey(groupName))
                {
                    _groupDict.Add(groupName, totalLives);
                }
                else
                {
                    _groupDict[groupName] += totalLives;
                }
            }
        }

        foreach (var kvp in groupDict)
        {
            ItemGroup group = GItemGroup.Group(kvp.Key);
            if (_groupDict.ContainsKey(kvp.Key))
            {
                if(_groupDict[kvp.Key] != groupDict[kvp.Key] && !group.IsCustomGoalAmount())
                {
                    checkGroupDict = false;
                    break;
                }
            }
            else
            {
                if (!group.IsCustomGoalAmount())
                {
                    checkGroupDict = false;
                    break;
                }
            }
        }
        Assert(checkGroupDict, "groupDict is not correct!");
        #endregion

        #region Check Tile Dict
        bool checkTileDict = true;

        // Check if tileDict has unique keys for vector field
        TileDict _tileDict = new TileDict(tileDict);
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                _tileDict.Remove(new Vector2(r, c));
            }
        }
        if (_tileDict.Count != 0) checkTileDict = false;

        // Check if tileDict has no overlapping forceToFilled items and items at pos have same size
        foreach (var kvp in tileDict)
        {
            int forceToFilledItemCount = 0;
            var itemsAtPos = GetItemsAtPos(kvp.Key);

            if (itemsAtPos.Count <= 1) continue;

            Vector2 refSize = itemsAtPos.First().size;
            foreach (var item in itemsAtPos)
            {
                if (item.Group().forceToFilled)
                {
                    forceToFilledItemCount++;
                }

                if(item.size != refSize || forceToFilledItemCount > 1)
                {
                    checkTileDict = false;
                }
            }

            if (!checkTileDict) break;
        }
        Assert(checkTileDict, "tileDict is not correct!");
        #endregion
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

public class ItemGroupDictKeyComparer : IComparer<KeyValuePair<string, int>>
{
    public int Compare(KeyValuePair<string, int> x, KeyValuePair<string, int> y)
    {
        return x.Key.CompareTo(y.Key);
    }
}

public class TileItemsComparer : IComparer<string>
{
    public int Compare(string x, string y)
    {
        Item itemX = GItem.Item(x);
        Item itemY = GItem.Item(y);

        if(itemX != null && itemY != null)
        {
            return itemY.prefab.GetComponent<SpriteRenderer>().sortingOrder - itemX.prefab.GetComponent<SpriteRenderer>().sortingOrder;
        }
        return x.CompareTo(y);
    }
}

public class SelectLevelPopup : EditorWindow
{
    int maxLevels;
    int levelsPerPage = 100;
    int currentPage;
    int maxPages;
    string[] pageNames;
    bool loaded;

    public static void Init()
    {
        float width = 1034f;
        float height = 350f;

        SelectLevelPopup popUp = CreateInstance<SelectLevelPopup>();
        popUp.position = new Rect((1920f - width) * 0.5f, (1200f - height) * 0.5f, width, height);
        popUp.ShowPopup();
    }

    void OnGUI()
    {
        List<Level> levels = GLevel.LevelList().levels;

        if(levels == null || levels.Count == 0)
        {
            GLog.LogError("no levels found");
            Close();
            return;
        }

        maxLevels = levels.LastOrDefault().index;
        maxPages = Mathf.CeilToInt((float)maxLevels / levelsPerPage);

        if (!loaded)
        {
            pageNames = new string[maxPages];
            for (int i = 0; i < pageNames.Length; i++)
            {
                pageNames[i] = (i * levelsPerPage + 1).ToString() + "-" + Mathf.Min((i + 1) * levelsPerPage, maxLevels).ToString();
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

        int levelIndex = currentPage * levelsPerPage;
        for (int i = 0; i < (int)(levelsPerPage * 0.1f); i++)
        {
            EditorGUILayout.BeginHorizontal();
            for (int j = 0; j < 10; j++)
            {
                levelIndex++;

                if(levelIndex > maxLevels)
                {
                    break;
                }

                GUIStyle levelButtonStyle = new GUIStyle(GUI.skin.button);
                if(!levels.Exists(o => o.index == levelIndex))
                {
                    levelButtonStyle.normal.textColor = new Color(1f, 0.5f, 0.5f);
                }

                if (GUILayout.Button(levelIndex.ToString(), levelButtonStyle, GUILayout.Width(100f), GUILayout.Height(20f)))
                {
                    LevelEditor.Instance.LoadLevelIndex(levelIndex);
                    Close();
                }
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}