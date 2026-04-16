using UnityEngine;

[System.Serializable]
public class ItemGroup
{
    public string name, description, spawnItemName;
    public bool forceToFilled, isShield, isGoal, isUnbreakable, isPlaceable, isParasite;
    public Sprite icon;

    public ItemGroup(string name, string description, bool forceToFilled, bool isShield, bool isGoal, bool isUnbreakable, bool isPlaceable, bool isParasite, string spawnItemName, Sprite icon)
    {
        this.name = name;
        this.description = description;
        this.forceToFilled = forceToFilled;
        this.isShield = isShield;
        this.isGoal = isGoal;
        this.isUnbreakable = isUnbreakable;
        this.isPlaceable = isPlaceable;
        this.isParasite = isParasite;
        this.spawnItemName = spawnItemName;
        this.icon = icon;
    }

    public bool IsCustomGoalAmount()
    {
        return isGoal && (isUnbreakable || !isPlaceable);
    }

    public GroupType Type()
    {
        var groupSettings = ItemGroupSetting.GetSettingsList();
        ItemGroupSetting gs = groupSettings.Find(o =>
        o.forceToFilled == forceToFilled &&
        o.isShield == isShield &&
        o.isGoal == isGoal &&
        o.isUnbreakable == isUnbreakable &&
        o.isPlaceable == isPlaceable);

        return gs == null ? GroupType.Custom : gs.groupType;
    }
}
