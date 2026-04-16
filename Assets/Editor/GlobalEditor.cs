using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class GE
{
    public static void RemoveItemTag(this Level l, string itemTag)
    {
        if (l != null)
        {
            KeyValuePair<Vector2, string>[] tiles = l.tileDict.ToArray();
            string goalNameOfItem = GItem.Item(itemTag).groupName;
            bool deleteGoal = true;
            for (int i = 0; i < tiles.Length; i++)
            {
                string itemNames = tiles[i].Value;
                List<string> itemNamesList = itemNames.Split(char.Parse(",")).ToList();
                if (deleteGoal && itemNamesList.Exists(o => o != itemTag && GItem.Item(o) != null && GItem.Item(o).groupName == goalNameOfItem))
                {
                    deleteGoal = false;
                }
                itemNamesList.Remove(itemTag);
                l.tileDict[tiles[i].Key] = string.Join(",", itemNamesList);
            }

            if (l.ContainsGoalTag(goalNameOfItem) && deleteGoal)
            {
                l.groupDict.Remove(goalNameOfItem);

                if (l.groupDict.Count == 0)
                {
                    GLevel.LevelList().levels.Remove(GLevel.LevelList().levels.Find(o => o.index == l.index));
                    GLevel.LevelList().levels.Sort(new LevelComparer());
                    if (LevelEditor.Instance != null) LevelEditor.Instance.Reset();
                    EditorUtility.SetDirty(GLevel.LevelList());
                    return;
                }
            }

            GLevel.LevelList().levels[l.index - 1] = l;
            GLevel.LevelList().levels.Sort(new LevelComparer());
            if (LevelEditor.Instance != null) LevelEditor.Instance.Reset();
            EditorUtility.SetDirty(GLevel.LevelList());
        }
    }

    public static List<string> GetItemNamesAtPos(this TileDict tileDict, Vector2 pos)
    {
        return tileDict[pos] != "" ? tileDict[pos].Split(char.Parse(",")).ToList() : new List<string>();
    }
    public static List<Item> GetItemsAtPos(this TileDict tileDict,  Vector2 pos)
    {
        List<Item> items = new List<Item>();
        if (tileDict.ContainsKey(pos))
        {
            foreach (string name in tileDict.GetItemNamesAtPos(pos))
            {
                Item item = GItem.Item(name);
                items.Add(item);
            }
        }
        return items;
    }
    public static List<string> ConvertItemToNameList(List<Item> items)
    {
        List<string> itemNames = new List<string>();
        foreach (Item item in items)
        {
            itemNames.Add(item.name);
        }
        return itemNames;
    }
    public static void SetItemNamesAtPos(this TileDict tileDict, List<string> itemNames, Vector2 pos)
    {
        itemNames.Sort(new TileItemsComparer());
        tileDict[pos] = itemNames.Count == 0 ? "" : string.Join(",", itemNames);
    }
    public static void SetItemNamesAtPos(this TileDict tileDict, List<Item> items, Vector2 pos)
    {
        var itemNames = ConvertItemToNameList(items);
        itemNames.Sort(new TileItemsComparer());
        tileDict[pos] = itemNames.Count == 0 ? "" : string.Join(",", itemNames);
    }

    public static void RemoveAllItemsAtPos(this TileDict tileDict, Vector2 pos)
    {
        foreach (string name in tileDict.GetItemNamesAtPos(pos))
        {
            tileDict.RemoveItemAtPos(name, pos);
        }
    }

    public static void AddItemAtPos(this TileDict tileDict, string itemName, Vector2 pos)
    {
        Item item = GItem.Item(itemName);
        for (int x = 0; x < item.size.x; x++)
        {
            for (int y = 0; y < item.size.y; y++)
            {
                Vector2 offset = new Vector2(x, y);
                Vector2 _pos = pos + offset;
                string itemNameToAdd;
                if (offset == Vector2.zero)
                {
                    itemNameToAdd = itemName;
                }
                else
                {
                    tileDict.RemoveAllItemsAtPos(_pos);
                    itemNameToAdd = "placeholder";
                }
                var names = tileDict.GetItemNamesAtPos(_pos);
                names.Add(itemNameToAdd);
                tileDict.SetItemNamesAtPos(names, _pos);
            }
        }
    }
    public static void RemoveItemAtPos(this TileDict tileDict, string itemName, Vector2 pos)
    {
        Item item = GItem.Item(itemName);
        for (int x = 0; x < item.size.x; x++)
        {
            for (int y = 0; y < item.size.y; y++)
            {
                Vector2 offset = new Vector2(x, y);
                Vector2 _pos = pos + offset;
                var names = tileDict.GetItemNamesAtPos(_pos);
                if (offset == Vector2.zero)
                {
                    names.RemoveAll(o => o == itemName);
                }
                else if (!tileDict.GetItemsAtPos(pos).Exists(o => o.name != itemName))
                {
                    names.RemoveAll(o => o == "placeholder");
                }
                tileDict.SetItemNamesAtPos(names, _pos);
            }
        }
    }
    public static void SubstitudeItemAtPos(this TileDict tileDict, string oldItemName, Item newItem, Vector2 pos)
    {
        tileDict.RemoveItemAtPos(oldItemName, pos);
        string newItemName = newItem.name;
        for (int x = 0; x < newItem.size.x; x++)
        {
            for (int y = 0; y < newItem.size.y; y++)
            {
                Vector2 offset = new Vector2(x, y);
                Vector2 _pos = pos + offset;
                string itemNameToAdd;
                if (offset == Vector2.zero)
                {
                    itemNameToAdd = newItemName;
                }
                else
                {
                    tileDict.RemoveAllItemsAtPos(_pos);
                    itemNameToAdd = "placeholder";
                }
                var names = tileDict.GetItemNamesAtPos(_pos);
                names.Add(itemNameToAdd);
                tileDict.SetItemNamesAtPos(names, _pos);
            }
        }
    }
}