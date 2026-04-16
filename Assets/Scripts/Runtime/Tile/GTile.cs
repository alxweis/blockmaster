using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public static class GTile
{
    public static GameObject TilePrefab()
    {
        return Resources.Load<GameObject>("Prefabs/Raws/Tile");
    }
    public static List<Tile> Tiles(this List<List<Tile>> lines)
    {
        List<Tile> tiles = new List<Tile>();
        foreach (List<Tile> line in lines)
        {
            foreach (Tile tile in line)
            {
                tiles.Add(tile);
            }
        }
        return tiles;
    }
    public static void Hit(this TileDict tileDict, Vector2 pos)
    {
        List<string> itemNames = GItem.ItemNamesAtPos(tileDict, pos).ToList();
        if (itemNames == null || itemNames.Count == 0)
        {
            tileDict[pos] = "";
            return;
        }

        Item item = GItem.Item(itemNames[0]);
        int lives = item != null ? item.TotalLives() : 1;
        if (lives > 1)
        {
            itemNames[0] = itemNames[0].Split(char.Parse("_"))[0] + "_" + (lives - 1).ToString();
        }
        else
        {
            itemNames.RemoveAt(0);
        }

        tileDict[pos] = string.Join(",", itemNames);
    }
    public static int TotalLivesOfTile(this TileDict tileDict, Vector2 pos)
    {
        List<Item> items = GItem.ItemsAtPos(tileDict, pos);
        int totalLives = 0;
        foreach (Item item in items)
        {
            totalLives += item.TotalLives();
        }
        return totalLives;
    }

    public static Sequence PulseFade(SpriteRenderer sprite, float frq)
    {
        if (sprite == null)
        {
            return null;
        }

        float originAlpha = sprite.material.color.a;
        float dur = 0.5f / frq;

        Sequence seq = DOTween.Sequence();
        seq
            .Append(sprite.material.DOFade(originAlpha * 0.5f, dur))
            .SetLoops(-1, LoopType.Yoyo);

        seq.OnKill(() =>
        {
            Color tmp = sprite.material.color;
            tmp.a = originAlpha;
            sprite.material.color = tmp;
        });

        seq.Play();
        return seq;
    }
    public static Sequence PulseTextColor(TextMeshPro text, float frq, Color endColor)
    {
        if (text == null)
        {
            return null;
        }

        Color startColor = text.color;
        float dur = 0.5f / frq;

        Sequence seq = DOTween.Sequence();
        seq
            .Append(text.DOColor(endColor, dur))
            .SetLoops(-1, LoopType.Yoyo);

        seq.OnKill(() =>
        {
            text.color = startColor;
        });

        seq.Play();
        return seq;
    }
}

public enum TileHitDir
{
    None,
    Horizontal,
    Vertical
}

public enum TileState
{
    Empty,
    Filled
}

#if UNITY_EDITOR
public enum TileAction
{
    None,
    Add,
    Remove,
    Substitute
}
#endif