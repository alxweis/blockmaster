using System;
using System.Collections.Generic;

[System.Serializable]
public class ChestStorage
{
    public List<ChestBonus> chestBonuses;
}

[System.Serializable]
public class ChestBonus
{
    public ChestType type;
    public string id, mainText, subText;

    public ChestBonus(ChestType type, string mainText = "", string subText = "")
    {
        id = Guid.NewGuid().ToString();
        this.type = type;
        this.mainText = mainText == "" ? DefaultMainText() : mainText;
        this.subText = subText == "" ? DefaultSubText() : subText;
    }

    string DefaultMainText()
    {
        return type.ToString();
    }

    string DefaultSubText()
    {
        return "Open now!";
    }
}
