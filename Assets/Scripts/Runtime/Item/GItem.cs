using System.Collections.Generic;
using UnityEngine;

public static class GItem
{
    public static Item Item(string name)
    {
        return ItemList().items.Find(i => i.name == name);
    }
    public static string[] AllItemNames()
    {
        List<string> itemNames = new List<string>();

        foreach (Item item in ItemList().items)
        {
            itemNames.Add(item.name);
        }
        return itemNames.ToArray();
    }
    public static string[] ItemNamesAtPos(this TileDict tileDict, Vector2 pos)
    {
        return tileDict[pos].Split(char.Parse(","));
    }
    public static List<Item> ItemsAtPos(this TileDict tileDict, Vector2 pos)
    {
        List<Item> items = new List<Item>();
        if (tileDict.ContainsKey(pos))
        {
            foreach (string name in tileDict.ItemNamesAtPos(pos))
            {
                Item item = Item(name);
                if (item != null)
                {
                    items.Add(item);
                }
            }
        }
        return items;
    }
    public static ItemList ItemList()
    {
        return Resources.Load<ItemList>("Item List");
    }
}

public enum AffectTileState
{
    None,
    ForceToFilled
}