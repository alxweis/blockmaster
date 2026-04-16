using UnityEngine;

[System.Serializable]
public class Item
{
    public string name;
    public GameObject prefab;
    public string groupName;
    public Vector2Int size;
    public Sprite icon;

    public Item(string name, GameObject prefab, string goalName, Vector2Int size, Sprite icon)
    {
        this.name = name;
        this.prefab = prefab;
        this.groupName = goalName;
        this.size = size;
        this.icon = icon;
    }

    public ItemGroup Group()
    {
        return GItemGroup.Group(groupName);
    }

    public int TotalLives()
    {
        string[] split = name.Split(char.Parse("_"));
        if (split != null && split.Length > 1)
        {
            return split[1].TryParseInt(1);
        }
        return 1;
    }
}