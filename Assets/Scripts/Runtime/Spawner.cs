public abstract class Spawner : ItemBehaviour
{
    string spawnItemName;

    void Start()
    {
        spawnItemName = item.Group().spawnItemName;
    }

    void Update()
    {

    }

    public override void OnMove()
    {

    }

    public override void PreHit(int amount = 1)
    {

    }

    protected override void Hit(int amount = 1)
    {
        GLog.LogWarning("Missing Animation!");
        Tile randomTile = GameBoard.Instance.RandomEmptyTile();
        randomTile.AddItem(spawnItemName);
    }

    public override void Destroy()
    {

    }
}
