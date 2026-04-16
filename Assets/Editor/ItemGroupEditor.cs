using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemGroupEditor : EditorWindow
{
    public static ItemGroupEditor Instance
    {
        get { return GetWindow<ItemGroupEditor>(); }
    }

    int selectedGroup, selSpawnItemName;
    string newGroupName, description, spawnItemName;
    GroupType groupType;
    bool forceToFilled, isShield, isGoal, isUnbreakable, isPlaceable, isParasite;
    Sprite icon;

    List<ItemGroup> groups;
    ItemGroupList groupList;
    List<string> groupNames, itemNames;

    List<ItemGroupSetting> groupSettings;

    bool exists, canBeSaved, loaded;
    GUIStyle headLine;
    List<string> errors;

    [MenuItem("Window/ItemGroup Editor")]
    public static void Init()
    {
        var win = GetWindow<ItemGroupEditor>("ItemGroup Editor");
        var icon = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Editor/Art/itemgroup.png", typeof(Texture2D));
        win.titleContent = new GUIContent("ItemGroup Editor", icon);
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

        Name();

        Description();

        Type();

        Icon();

        SaveButton();

        ReloadButton();

        ShowAllButton();

        ClearButton();

        DeleteButton();
    }

    void LoadExistingGroup()
    {
        ItemGroup group = groups.Find(o => o.name == SelectedGroup().name);
        newGroupName = group.name;
        description = group.description;
        #region Select Type
        ItemGroupSetting gs = groupSettings.Find(o =>
        o.forceToFilled == group.forceToFilled &&
        o.isShield == group.isShield &&
        o.isGoal == group.isGoal &&
        o.isUnbreakable == group.isUnbreakable &&
        o.isPlaceable == group.isPlaceable);

        if (gs == null)
        {
            SetCustomType(group.forceToFilled, group.isShield, group.isGoal, group.isUnbreakable, group.isPlaceable);
        }
        else
        {
            ResetType(gs.groupType);
        }

        isParasite = group.isParasite;
        selSpawnItemName = (group.spawnItemName == null || group.spawnItemName == "") ? 0 : itemNames.IndexOf(group.spawnItemName);
        #endregion
        icon = group.icon;
        // $$$ -> load variable from existing group (var = item.var)
    }

    bool IsMatching()
    {
        return groups.Exists(o =>
        o.name == GroupName()
        && o.name == newGroupName
        && o.description == description
        && o.forceToFilled == forceToFilled
        && o.isShield == isShield
        && o.isGoal == isGoal
        && o.isUnbreakable == isUnbreakable
        && o.isPlaceable == isPlaceable
        && o.isParasite == isParasite
        && o.spawnItemName == spawnItemName
        && o.icon == icon);
        // $$$ -> check if group is equal to existing (o.var == var)
    }

    void Reset()
    {
        selectedGroup = 0;
        newGroupName = "";
        description = "";
        ResetType(GroupType.Custom);
        icon = null;
        // $$$ -> set var to default value (var = 0)
    }

    ItemGroup NewItemGroup()
    {
        return new ItemGroup(GroupName(), (description != null && description != "") ? description : GetDescription(),
            forceToFilled, isShield, isGoal, isUnbreakable, isPlaceable, isParasite, spawnItemName, icon);
        // $$$ -> creates new group (var)
    }

    #region ItemGroup Editor
    void Lists()
    {
        groupList = GItemGroup.GroupList();
        groups = groupList.groups;
        groupNames = new List<string>() { "NEW" };
        for (int i = 0; i < groups.Count; i++)
        {
            groupNames.Add(groups[i].name);
        }

        var items = GItem.ItemList().items;
        itemNames = new List<string>() { "NONE" };
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].groupName != "block")
            {
                itemNames.Add(items[i].name);
            }
        }

        errors = new List<string>();

        groupSettings = ItemGroupSetting.GetSettingsList();
        // $$$ -> add settings
    }

    void Name()
    {
        EditorGUILayout.LabelField("Name", headLine);
        GUILayout.Space(10);

        EditorGUI.BeginChangeCheck();
        selectedGroup = EditorGUILayout.Popup("Select Name:", selectedGroup, groupNames.ToArray());
        exists = selectedGroup == 0 ? false : true;
        if (EditorGUI.EndChangeCheck())
        {
            loaded = false;
        }

        if (newGroupName != null)
        {
            GUI.enabled = groupNames[selectedGroup] != "match" && groupNames[selectedGroup] != "none";
            newGroupName = EditorGUILayout.TextField("New Name:", newGroupName.ToLower());
            Assert(!groups.Exists(o => o.name == newGroupName) || selectedGroup > 0,
                "New Name should not match existing!");
            GUI.enabled = true;
        }

        Assert(newGroupName != "", "New Name should not be empty!");

        if (exists)
        {
            if (!loaded)
            {
                LoadExistingGroup();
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

    void Description()
    {
        EditorGUILayout.LabelField("Description (autoset)", headLine);
        GUILayout.Space(10);

        if (description != null)
        {
            description = EditorGUILayout.TextArea(description);
        }
        GUILayout.Space(10);
    }

    void Type()
    {
        EditorGUILayout.LabelField("Type", headLine);
        GUILayout.Space(10);
        EditorGUI.BeginChangeCheck();
        groupType = (GroupType)EditorGUILayout.EnumPopup("Select Type:", groupType);
        if (EditorGUI.EndChangeCheck() && loaded)
        {
            ResetType(groupType);
        }

        #region Custom Menu
        bool customEnabled = groupType == GroupType.Custom;
        GUI.enabled = customEnabled;

        forceToFilled = EditorGUILayout.Toggle("Force To Filled: ", forceToFilled);

        GUI.enabled = customEnabled && !forceToFilled;
        if (forceToFilled) isShield = false;
        isShield = EditorGUILayout.Toggle("Is Shield: ", isShield);
        GUI.enabled = customEnabled;

        isGoal = EditorGUILayout.Toggle("Is Goal:", isGoal);

        GUI.enabled = customEnabled && forceToFilled;
        if (!forceToFilled) isUnbreakable = false;
        isUnbreakable = EditorGUILayout.Toggle("Is Unbreakable:", isUnbreakable);
        GUI.enabled = customEnabled;

        isPlaceable = EditorGUILayout.Toggle("Is Placable in Editor:", isPlaceable);
        GUI.enabled = true;

        GUILayout.Space(5);
        if (groupType == GroupType.Obstacle)
        {
            isParasite = EditorGUILayout.Toggle("Is Parasite:", isParasite);
        }
        else if (groupType == GroupType.Spawner)
        {
            selSpawnItemName = EditorGUILayout.Popup("Select Spawn Item: ", selSpawnItemName, itemNames.ToArray());
            spawnItemName = itemNames[selSpawnItemName];
            Assert(selSpawnItemName > 0, "Selected SpawnItemName can't be NONE!");
        }
        #endregion

        GUILayout.Space(10);
    }

    void Icon()
    {
        EditorGUILayout.LabelField("Icon", headLine);
        GUILayout.Space(10);

        icon = (Sprite)EditorGUILayout.ObjectField("Select Icon:", icon, typeof(Sprite), true);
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

        Assert(!IsMatching(), "ItemGroup is matching with existing!");
        DisplayErrors();

        GUI.enabled = canBeSaved;
        string saveButtonText = exists ? "update" : "create";

        if (GUILayout.Button(saveButtonText, style))
        {
            GUI.FocusControl(null);

            ItemGroup newGroup = NewItemGroup();

            if (exists)
            {
                #region Update Items and Levels
                if(newGroupName != "" && GItemGroup.GroupList().groups[groups.IndexOf(SelectedGroup())].name != newGroupName)
                {
                    ItemEditor.UpdateItemGroup(SelectedGroup().name, newGroupName);
                    LevelEditor.UpdateItemGroup(SelectedGroup().name, newGroupName);
                }
                #endregion

                GItemGroup.GroupList().groups[groups.IndexOf(SelectedGroup())] = newGroup;
            }
            else
            {
                GItemGroup.GroupList().groups.Add(newGroup);
            }
            GItemGroup.GroupList().groups.Sort(new ItemGroupComparer());

            GLog.LogSucces(saveButtonText + "d " + GroupName() + " itemgroup");
            loaded = false;
            EditorUtility.SetDirty(groupList);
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
            Selection.activeObject = groupList;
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
            string groupName = GroupName();

            List<Item> groupItems = GItem.ItemList().items.FindAll(o => o.groupName == groupName);

            if (groupItems.Count > 0)
            {
                EditorGUILayout.EndHorizontal();
                DeleteItemGroupWarningPopUp.Init(groupItems, groupName);
                return;
            }
            #endregion

            Delete(groupName);
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();
    }

    #region Help Functions
    public void Delete(string groupName)
    {
        GItemGroup.GroupList().groups.Remove(groups.Find(o => o.name == groupName));
        GItemGroup.GroupList().groups.Sort(new ItemGroupComparer());

        GLog.LogSucces("deleted " + groupName + " itemgroup");
        Reset();
        EditorUtility.SetDirty(groupList);
    }

    ItemGroup SelectedGroup()
    {
        return groups.Find(o => o.name == groupNames[selectedGroup]);
    }

    string GroupName()
    {
        if (exists)
        {
            if (SelectedGroup() != null && (newGroupName == "" || newGroupName == SelectedGroup().name))
            {
                return SelectedGroup().name;
            }
            else
            {
                return newGroupName;
            }
        }
        else
        {
            return newGroupName;
        }
    }

    string GetDescription()
    {
        if (icon == null) return "";

        string groupName = GroupName();
        if (groupType == GroupType.Emitter)
        {
            return string.Format("Collect {0} by aligning blocks in the same line!", groupName.ToPlural());
        }
        else if (groupType == GroupType.Marker)
        {
            return string.Format("Destroy {0} by aligning blocks in the same line!", groupName.ToPlural());
        }
        else if (groupType == GroupType.Obstacle)
        {
            if (isParasite)
            {
                return string.Format("Destroy {0} by aligning blocks in the same line!\nIf you don't hit {1} at least once per move, a new one will spawn!",
                    groupName.ToPlural(), groupName.WithAOrAn());
            }
            return string.Format("Destroy {0} by aligning blocks in the same line!", groupName.ToPlural());
        }
        else if (groupType == GroupType.Spawner)
        {
            return string.Format("A {0} cannot be destroyed. If you hit it anyway, it will emit {1}.\nTherefore, try to avoid hitting this item!",
                groupName, spawnItemName.WithAOrAn());
        }
        return "Match rows or columns of blocks!";
    }

    void ResetType(GroupType type)
    {
        if (groupSettings == null) Lists();
        groupType = type;
        ItemGroupSetting gs = groupSettings.Find(o => o.groupType == type);
        forceToFilled = gs.forceToFilled;
        isShield = gs.isShield;
        isGoal = gs.isGoal;
        isUnbreakable = gs.isUnbreakable;
        isPlaceable = gs.isPlaceable;

        isParasite = false;
        selSpawnItemName = 0;
        spawnItemName = "";
    }
    void SetCustomType(bool forceToFilled, bool isShield, bool isGoal, bool isUnbreakable, bool isPlaceable)
    {
        groupType = GroupType.Custom;
        this.forceToFilled = forceToFilled;
        this.isShield = isShield;
        this.isGoal = isGoal;
        this.isUnbreakable = isUnbreakable;
        this.isPlaceable = isPlaceable;

        isParasite = false;
        selSpawnItemName = 0;
        spawnItemName = "";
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

public class ItemGroupComparer : IComparer<ItemGroup>
{
    public int Compare(ItemGroup a, ItemGroup b)
    {
        return a.name.CompareTo(b.name);
    }
}

public class DeleteItemGroupWarningPopUp : EditorWindow
{
    public List<Item> groupItems;
    public string group;

    public static void Init(List<Item> groupItems, string groupName)
    {
        float width = 1034f;
        float height = 350f;

        DeleteItemGroupWarningPopUp popUp = CreateInstance<DeleteItemGroupWarningPopUp>();
        popUp.position = new Rect((1920f - width) * 0.5f, (1200f - height) * 0.5f, width, height);
        popUp.groupItems = groupItems;
        popUp.group = groupName;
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

        if(groupItems.Count > 0)
        {
            string error = "ItemGroup '" + group + "' cannot be deleted. The item ";
            for (int i = 0; i < groupItems.Count; i++)
            {
                error += "'" + groupItems[i].name + "'";

                if(i < groupItems.Count - 1)
                {
                    error += ", ";
                }
            }
            error += " belongs to it.";

            GUILayout.Label(GLog.LogError(error, false), info);
        }

        GUILayout.Space(10);

        if (groupItems.Count > 0)
        {
            for (int i = 0; i < groupItems.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(groupItems[i].name + ":");
                if (GUILayout.Button("edit", GUILayout.Height(40)))
                {
                    var win = GetWindow<ItemEditor>("ItemEditor");
                    win.LoadItem(groupItems[i].name);
                    win.Show();
                    Close();
                }
                EditorGUILayout.EndHorizontal();
            }
        }
    }
}