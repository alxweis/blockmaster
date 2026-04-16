using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.U2D;

public static class GShape
{
    public static ShapeData FindData(this List<ShapeData> shapeDatas, ShapeID id)
    {
        return shapeDatas.Find(o => o.id.listID == id.listID && o.id.shapeID == id.shapeID);
    }
    public static bool ExistsData(this List<ShapeData> shapeDatas, ShapeID id)
    {
        return shapeDatas.Exists(o => o.id.listID == id.listID && o.id.shapeID == id.shapeID);
    }

    public static Sprite GetBlockSprite(string shape)
    {
        return Resources.Load<SpriteAtlas>("Art/BlockAtlas").GetSprite(shape);
    }

    public static Color ShapeColor(Shape shape)
    {
        if (shape == null)
        {
            return GConfig.Config().blockColor;
        }
        return GConfig.Config().BlockColor(shape.sprite.name.Replace("(Clone)", ""));
    }

    public static float CalcAverageBlockSize(ShapeDataList shapeDataList)
    {
        float x = 0f;
        List<ShapeData> datas = shapeDataList.AllShapeData();
        foreach (ShapeData data in datas)
        {
            x += Mathf.Max(data.columns, data.rows);
        }
        x /= datas.Count;
        shapeDataList.averageBlockSize = x;
        return x;
    }
    public static float CalcDeviation(ShapeDataList shapeDataList)
    {
        float avg = CalcAverageBlockSize(shapeDataList);
        float sum = 0f;
        List<ShapeData> datas = shapeDataList.AllShapeData();
        foreach (ShapeData data in datas)
        {
            int size = Mathf.Max(data.columns, data.rows);
            sum += (size - avg) * (size - avg);
        }
        float x = Mathf.Sqrt(sum / datas.Count);
        shapeDataList.deviation = x;
        return x;
    }

    public static ShapeDataList[] ShapeDataLists()
    {
        return Resources.LoadAll<ShapeDataList>("ShapeData Lists");
    }
    public static ShapeDataList ShapeDataList(string name)
    {
        return Resources.Load<ShapeDataList>("ShapeData Lists/" + name);
    }

    public static List<ItemBehaviour> ItemInstances(this ShapeContainer container)
    {
        if (container.shapeTransform == null) return new List<ItemBehaviour>();
        return container.shapeTransform.GetComponentsInChildren<ItemBehaviour>().ToList();
    }
}

[System.Serializable]
public struct ShapeID
{
    public int shapeID, listID;

    public ShapeID(int localId, int globalId)
    {
        this.shapeID = localId;
        this.listID = globalId;
    }

    public override string ToString()
    {
        return listID.ToString("00") + "-" + shapeID.ToString("00");
    }
}

public enum ShapeSize
{
    Small = 0,
    Big = 1
};

public enum ShapeMode
{
    Classic = 0,
    Advanced = 1
}