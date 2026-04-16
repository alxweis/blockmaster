using System.Collections.Generic;
using UnityEngine;

public static class GItemGroup
{
    public static ItemGroup Group(string name)
    {
        return GroupList().groups.Find(g => g.name == name);
    }
    public static string[] GroupNames()
    {
        List<string> groupNames = new List<string>();

        foreach (ItemGroup g in GroupList().groups)
        {
            groupNames.Add(g.name);
        }
        return groupNames.ToArray();
    }
    public static int GroupNameAmount(this TileDict tileDict, Vector2 gridPos, string groupName)
    {
        List<Item> items = GItem.ItemsAtPos(tileDict, gridPos);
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
    public static ItemGroupList GroupList()
    {
        return Resources.Load<ItemGroupList>("Item Group List");
    }
}

public class ItemGroupSetting
{
    public GroupType groupType;
    public bool forceToFilled, isShield, isGoal, isUnbreakable, isPlaceable;

    public ItemGroupSetting(GroupType groupType, bool forceToFilled, bool isShield, bool isGoal, bool isUnbreakable, bool isPlaceable)
    {
        this.groupType = groupType;
        this.forceToFilled = forceToFilled;
        this.isShield = isShield;
        this.isGoal = isGoal;
        this.isUnbreakable = isUnbreakable;
        this.isPlaceable = isPlaceable;
    }

    public static ItemGroupSetting CustomBase()
    {
        return new ItemGroupSetting(GroupType.Custom, false, false, false, false, true);
    }
    public static ItemGroupSetting EmitterBase()
    {
        return new ItemGroupSetting(GroupType.Emitter, true, false, true, true, true);
    }
    public static ItemGroupSetting MarkerBase()
    {
        return new ItemGroupSetting(GroupType.Marker, false, false, true, false, true);
    }
    public static ItemGroupSetting ObstacleBase()
    {
        return new ItemGroupSetting(GroupType.Obstacle, true, false, true, false, true);
    }
    public static ItemGroupSetting SpawnerBase()
    {
        return new ItemGroupSetting(GroupType.Spawner, true, false, false, true, true);
    }

    public static List<ItemGroupSetting> GetSettingsList()
    {
        var groupSettings = new List<ItemGroupSetting>();
        groupSettings.Add(CustomBase());
        groupSettings.Add(EmitterBase());
        groupSettings.Add(MarkerBase());
        groupSettings.Add(ObstacleBase());
        groupSettings.Add(SpawnerBase());
        return groupSettings;
    }
}

public enum GroupType
{
    Custom,
    Obstacle,
    Emitter,
    Marker,
    Spawner
}