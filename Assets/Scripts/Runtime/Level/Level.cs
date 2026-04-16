[System.Serializable]
public class Level
{
    public int index;
    public ShapeMode shapeMode;
    public ItemGroupDict groupDict;
    public int rows, columns;
    public TileDict tileDict;

    public Level(int index, ShapeMode shapeMode, ItemGroupDict groupDict, int rows, int columns, TileDict tileDict)
    {
        this.index = index;
        this.shapeMode = shapeMode;
        this.groupDict = groupDict;
        this.rows = rows;
        this.columns = columns;
        this.tileDict = tileDict;
    }
}