using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ShapeDataList : ScriptableObject
{
    public float averageBlockSize, deviation;
    public List<ShapeDataList> includedLists;
    public List<ShapeData> shapeDatas;

    public int Id()
    {
        return int.Parse(name.Split(char.Parse("_"))[0]);
    }
    public string Name()
    {
        return name.Split(char.Parse("_"))[1];
    }

    public List<ShapeData> AllShapeData()
    {
        List<ShapeData> datas = new List<ShapeData>(shapeDatas);
        foreach (ShapeDataList list in includedLists)
        {
            datas.AddRange(list.shapeDatas);
        }
        return datas;
    }
}
