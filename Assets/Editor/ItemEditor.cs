using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemEditor : EditorWindow
{
    public static ItemEditor Instance
    {
        get { return GetWindow<ItemEditor>(); }
    }

    int selectedItem;
    string newItemName;
    GameObject prefab;
    int selectedGroup;
    Vector2Int size;
    Sprite icon;

    List<ItemGroup> groups;
    List<string> groupNames;
    
    ItemList itemList;
    List<Item> items;
    List<string> itemNames;

    bool exists, canBeSaved, loaded, showBlocks;
    GUIStyle headLine;
    List<string> errors;

    [MenuItem("Window/Item Editor")]
    public static void Init()
    {
        var win = GetWindow<ItemEditor>("Item Editor");
        var icon = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/item.png", typeof(Texture2D));
        win.titleContent = new GUIContent("Item Editor", icon);
    }

    void OnGUI()
    {
        canBeSaved = true;

        Lists();

        #region HeadlineStyle
        headLine = new GUIStyle();
        headLine.normal.textColor = Color.white;
        headLine.fontStyle = FontStyle.Bold;
        headLine.fontSize = 20;
        #endregion

        NameAndPrefab();

        BelongsToItemGroup();

        Size();

        Icon();

        SaveButton();

        ReloadButton();

        ShowAllButton();

        ClearButton();

        DeleteButton();
    }

    void LoadExistingItem()
    {
        Item item = items.Find(o => o.name == SelectedItem().name);
        newItemName = item.name;
        prefab = item.prefab;
        selectedGroup = groupNames.IndexOf(item.groupName);
        size = item.size;
        icon = item.icon;
        // $$$ -> load variable from existing item (var = item.var)
    }

    bool IsMatching()
    {
        return items.Exists(o =>
        o.name == ItemName() &&
        ReferenceEquals(o.prefab, prefab) &&
        o.groupName == groupNames[selectedGroup] &&
        ReferenceEquals(o.icon, icon) &&
        o.size == size);
        // $$$ -> check if item is equal to existing (o.var == var)
    }

    void Reset()
    {
        selectedItem = 0;
        newItemName = "";
        prefab = null;
        icon = null;
        selectedGroup = 0;
        size = Vector2Int.one;
        // $$$ -> set var to default value (var = 0)
    }

    Item NewItem()
    {
        return new Item(ItemName(), prefab, groupNames[selectedGroup], size, icon);
        // $$$ -> creates new item (var)
    }

    #region Item Editor
    void Lists()
    {
        groups = GItemGroup.GroupList().groups;
        groupNames = new List<string>();
        for (int i = 0; i < groups.Count; i++)
        {
            groupNames.Add(groups[i].name);
        }

        itemList = GItem.ItemList();
        items = itemList.items;
        itemNames = new List<string>() { "NEW" };
        for (int i = 0; i < items.Count; i++)
        {
            itemNames.Add(items[i].name);
        }

        if (!showBlocks)
        {
            itemNames.RemoveAll(o => GItem.Item(o) != null && GItem.Item(o).groupName == "block");
        }

        errors = new List<string>();
    }

    void NameAndPrefab()
    {
        EditorGUILayout.LabelField("Name and Prefab", headLine);
        GUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();
        EditorGUI.BeginChangeCheck();
        selectedItem = EditorGUILayout.Popup("Select Name: ", selectedItem, itemNames.ToArray());
        exists = selectedItem == 0 ? false : true;
        if (EditorGUI.EndChangeCheck())
        {
            loaded = false;
        }

        showBlocks = EditorGUILayout.Toggle("Show Blocks: ", showBlocks);
        EditorGUILayout.EndHorizontal();

        bool hasNameAndPrefab = groupNames[selectedGroup] != "none" && groupNames[selectedGroup] != "hidden";

        if (newItemName != null)
        {
            GUI.enabled = selectedItem == 0 || hasNameAndPrefab;
            newItemName = EditorGUILayout.TextField("New Name:", newItemName.ToLower());
            string newNameExistsError = "New Name should not match existing!";
            if (items.Exists(o => o.name == newItemName) && selectedItem == 0)
            {
                canBeSaved = false;
                errors.Add(newNameExistsError);
            }
            else
            {
                errors.Remove(newNameExistsError);
            }
            GUI.enabled = true;
        }
        string newNameError = "New Name should not be empty!";
        if (newItemName == "")
        {
            canBeSaved = false;
            errors.Add(newNameError);
        }
        else
        {
            errors.Remove(newNameError);
        }

        GUI.enabled = hasNameAndPrefab;
        prefab = (GameObject)EditorGUILayout.ObjectField("Prefab:", prefab, typeof(GameObject), true);
        GUI.enabled = true;
        string prefabError = "Prefab should not be null!";
        if(prefab == null && hasNameAndPrefab)
        {
            canBeSaved = false;
            errors.Add(prefabError);
        }
        else
        {
            errors.Remove(prefabError);
        }

        if (exists)
        {
            if (!loaded)
            {
                LoadExistingItem();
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

    void BelongsToItemGroup()
    {
        EditorGUILayout.LabelField("Belongs to ItemGroup", headLine);
        GUILayout.Space(10);

        selectedGroup = EditorGUILayout.Popup("Select:", selectedGroup, groupNames.ToArray());

        if (GUILayout.Button("+", GUILayout.Width(20), GUILayout.Height(20)))
        {
            ItemGroupEditor.Init();
        }

        GUILayout.Space(10);
    }

    void Size()
    {
        EditorGUILayout.LabelField("Size", headLine);
        GUILayout.Space(10);

        size = EditorGUILayout.Vector2IntField("Size: ", Vector2Int.Max(size, Vector2Int.one));

        GUILayout.Space(10);
    }

    void Icon()
    {
        EditorGUILayout.LabelField("Icon for LevelEditor", headLine);
        GUILayout.Space(10);

        icon = (Sprite)EditorGUILayout.ObjectField("Select Icon:", icon, typeof(Sprite), true);
        string iconError = "Icon should not be null!";
        if (icon == null && GItemGroup.Group(groupNames[selectedGroup]).isPlaceable)
        {
            canBeSaved = false;
            errors.Add(iconError);
        }
        else
        {
            errors.Remove(iconError);
        }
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

        Item newItem = NewItem();

        string matchingError = "Item is matching with existing!";
        if (IsMatching())
        {
            canBeSaved = false;
            errors.Add(matchingError);
        }
        else
        {
            errors.Remove(matchingError);
        }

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

        GUI.enabled = canBeSaved;
        string saveButtonText = exists ? "update" : "create";

        if (GUILayout.Button(saveButtonText, style))
        {
            GUI.FocusControl(null);
            if (exists)
            {
                #region Update Levels
                if (newItemName != "" && GItem.ItemList().items[items.IndexOf(SelectedItem())].name != newItemName)
                {
                    LevelEditor.UpdateItem(SelectedItem().name, newItem);
                }
                #endregion

                GItem.ItemList().items[items.IndexOf(SelectedItem())] = newItem;
            }
            else
            {
                GItem.ItemList().items.Add(newItem);
            }
            GItem.ItemList().items.Sort(new ItemComparer());

            GLog.LogSucces(saveButtonText + "d " + ItemName() + " item");
            loaded = false;
            EditorUtility.SetDirty(itemList);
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
            Selection.activeObject = itemList;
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
            Reset();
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

            #region Delete Warning
            string itemName = SelectedItem().name;

            List<Level> itemLevels = GLevel.LevelList().levels.FindAll(o => o.ContainsItemTag(itemName));

            if(itemLevels.Count > 0)
            {
                EditorGUILayout.EndHorizontal();
                DeleteItemWarningPopUp.Init(itemLevels, itemName);
                return;
            }
            #endregion

            Delete(itemName);
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();
    }

    public void Delete(string itemName)
    {
        GItem.ItemList().items.Remove(items.Find(o => o.name == itemName));
        GItem.ItemList().items.Sort(new ItemComparer());

        GLog.LogSucces("deleted " + itemName + " item");
        Reset();
        EditorUtility.SetDirty(itemList);
    }

    Item SelectedItem()
    {
        return items.Find(o => o.name == itemNames[selectedItem]);
    }

    string ItemName()
    {
        if (exists)
        {
            if (SelectedItem() != null && (newItemName == "" || newItemName == SelectedItem().name))
            {
                return SelectedItem().name;
            }
            else
            {
                return newItemName;
            }
        }
        else
        {
            return newItemName;
        }
    }

    public void LoadItem(string itemName)
    {
        Lists();
        selectedItem = itemNames.IndexOf(itemNames.Find(o => o == itemName));
        loaded = false;
    }

    public static void UpdateItemGroup(string oldGroupName, string newGroupName)
    {
        var itemList = GItem.ItemList();
        var items = itemList.items;
        foreach (var item in items)
        {
            if(item.groupName == oldGroupName)
            {
                item.groupName = newGroupName;
            }
        }
        EditorUtility.SetDirty(itemList);
    }
    #endregion
}

public class ItemComparer : IComparer<Item>
{
    public int Compare(Item a, Item b)
    {
        return a.name.CompareTo(b.name);
    }
}

public class DeleteItemWarningPopUp : EditorWindow
{
    public List<Level> itemLevels;
    public string itemName;

    public static void Init(List<Level> itemLevels, string itemName)
    {
        float width = 1034f;
        float height = 350f;

        DeleteItemWarningPopUp popUp = CreateInstance<DeleteItemWarningPopUp>();
        popUp.position = new Rect((1920f - width) * 0.5f, (1200f - height) * 0.5f, width, height);
        popUp.itemLevels = itemLevels;
        popUp.itemName = itemName;
        popUp.ShowPopup();
    }

    void OnGUI()
    {
        if (GUILayout.Button("close", GUILayout.Height(40)))
        {
            Close();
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
        GUILayout.Space(10);

        GUIStyle info = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            richText = true
        };

        if (itemLevels.Count > 0)
        {
            string error = "Item '" + itemName + "' cannot be deleted. The level ";
            for (int i = 0; i < itemLevels.Count; i++)
            {
                error += itemLevels[i].index.ToString();

                if (i < itemLevels.Count - 1)
                {
                    error += ", ";
                }
            }
            error += " uses it.";

            GUILayout.Label(GLog.LogError(error, false), info);
        }

        GUILayout.Space(10);

        if (itemLevels.Count > 0)
        {
            for (int i = 0; i < itemLevels.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("level " + itemLevels[i].index.ToString() + ":");
                if (GUILayout.Button("edit", GUILayout.Height(40)))
                {
                    var win = GetWindow<LevelEditor>("LevelEditor");
                    win.LoadLevelIndex(itemLevels[i].index);
                    win.Show();
                    Close();
                }
                EditorGUILayout.EndHorizontal();
            }
        }
    }
}