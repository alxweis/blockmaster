using System.Collections.Generic;
using UnityEngine;

public class ParentTile
{
    Tile tile;
    List<Tile> children;

    public ParentTile(Tile tile)
    {
        this.tile = tile;
        children = new List<Tile>();
    }

    public Tile Tile()
    {
        return tile;
    }

    public void AddChild(Tile child)
    {
        children.Add(child);
    }
    public bool ContainsChild(Tile child)
    {
        return children.Contains(child);
    }
    public void RemoveChild(Tile child)
    {
        children.Remove(child);
    }

    public void SetTileState(TileState state)
    {
        foreach (Tile child in children) child.state = state;
    }
    public void RemoveFromChildren()
    {
        foreach (Tile childs in children) childs.parent = null;
    }
}

struct HitInfo
{
    public Vector2 pos;
    public Vector2 dir;

    public HitInfo(Vector2 pos, Vector2 dir)
    {
        this.pos = pos;
        this.dir = dir;
    }
}