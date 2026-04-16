using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Shape : MonoBehaviour
{
    [HideInInspector] public ShapeID id;
    [HideInInspector] public Vector2 startOff;
    [HideInInspector] public Sprite sprite;

    Transform container;
    [HideInInspector] public List<BlockTr> blocks;

    void Start()
    {
        blocks = CreateBlockList();
    }

    public Vector2 ControllPos()
    {
        return blocks[0].tr.position;
    }

    public List<BlockTr> CreateBlockList()
    {
        List<BlockTr> _blocks = new List<BlockTr>();
        container = transform.GetChild(0);
        foreach (Transform tr in container)
        {
            string[] blockNameSplit = tr.name.Split('-');

            int row = blockNameSplit[1].TryParseInt();
            int column = blockNameSplit[2].TryParseInt();

            BlockTr block = new BlockTr(tr, row, column);
            if (!_blocks.Contains(block))
            {
                _blocks.Add(block);
            }
        }

        return _blocks;
    }

    public void Order(int order)
    {
        GetComponent<SortingGroup>().sortingOrder = order;
    }

    public void Select()
    {
        foreach (BlockTr b in blocks)
        {
            b.Shrink();
        }
    }

    public void Deselect()
    {
        foreach (BlockTr b in blocks)
        {
            b.Expand();
        }
    }

    public void Enable()
    {
        if (blocks != null)
        {
            foreach (BlockTr b in blocks)
            {
                Color c = b.tr.GetComponent<SpriteRenderer>().color;
                c.a = 1f;
                b.tr.GetComponent<SpriteRenderer>().color = c;
            }
        }
    }

    public void Disable()
    {
        if (blocks != null)
        {
            foreach (BlockTr b in blocks)
            {
                Color c = b.tr.GetComponent<SpriteRenderer>().color;
                c.a = 0.5f;
                b.tr.GetComponent<SpriteRenderer>().color = c;
            }
        }
    }
}

[System.Serializable]
public class BlockTr
{
    public int x, y;
    public Transform tr;

    public BlockTr(Transform tr, int x, int y)
    {
        this.x = x;
        this.y = y;
        this.tr = tr;
    }

    public void Highlight()
    {
        Expand();
        tr.GetComponent<SpriteRenderer>().material.SetFloat("_Intensity", 1.4f);
    }
    public void StopHighlight()
    {
        Shrink();
        tr.GetComponent<SpriteRenderer>().material.SetFloat("_Intensity", 1f);
    }

    public void Shrink()
    {
        tr.localScale = Vector2.one * 0.8f;
    }
    public void Expand()
    {
        tr.localScale = Vector2.one;
    }
}
