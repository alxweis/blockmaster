using System.Linq;
using UnityEngine;

[System.Serializable]
public class ShapeData
{
    [HideInInspector] public string name;
    public ShapeID id;
    public int rows, columns;
    public ShapeSize size;
    public Vector2 startOff;
    public BoolTileDict board;
    public Sprite sprite;

    public ShapeData(ShapeID id, int rows, int columns, ShapeSize size, BoolTileDict board, Sprite sprite)
    {
        this.id = id;
        this.rows = rows;
        this.columns = columns;
        this.size = size;
        this.board = board;
        this.sprite = sprite;

        for (int i = 0; i < this.board.Count; i++)
        {
            if (this.board.Values.ToArray()[i])
            {
                startOff = this.board.Keys.ToArray()[i];
                break;
            }
        }

        name = id.ToString();
    }
}
