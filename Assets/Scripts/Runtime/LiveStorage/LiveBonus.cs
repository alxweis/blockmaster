using System;
using System.Collections.Generic;

[System.Serializable]
public class LiveStorage
{
    public List<LiveBonus> liveBonuses;
}

[System.Serializable]
public class LiveBonus
{
    public string id, mainText, subText;

    public LiveBonus(string mainText, string subText)
    {
        id = Guid.NewGuid().ToString();
        this.mainText = mainText;
        this.subText = subText;
    }
}
