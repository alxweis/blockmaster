using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ParasiteManager : Singleton<ParasiteManager>
{
    public List<ParasiteCluster> clusters;

    void Awake()
    {
        clusters = new List<ParasiteCluster>();
    }

    public void Add(Parasite parasite)
    {
        string name = parasite.item.groupName;
        if(!ExistsCluster(name)) AddCluster(name);
        FindCluster(name).parasites.Add(parasite);
    }
    public void Remove(Parasite parasite)
    {
        string name = parasite.item.groupName;
        if (ExistsCluster(name))
        {
            FindCluster(name).parasites.Remove(parasite);
            FindCluster(name).gotHitInThisMove = true;
        }
    }
    public int GetAmount(string name)
    {
        return FindCluster(name).parasites.Count;
    }

    ParasiteCluster FindCluster(string name)
    {
        return clusters.Find(o => o.name == name);
    }
    void AddCluster(string name)
    {
        clusters.Add(new ParasiteCluster(name, new List<Parasite>(), false));
    }
    void RemoveCluster(string name)
    {
        clusters.RemoveAll(o => o.name == name);
    }
    bool ExistsCluster(string name)
    {
        return clusters.Exists(o => o.name == name);
    }

    public void UpdateClusters()
    {
        StartCoroutine(CUpdateClusters());
    }
    IEnumerator CUpdateClusters()
    {
        yield return new WaitUntil(() => GameBoard.Instance.NoActionsRun() && InputManager.Instance.NoActionsRun());
        foreach (ParasiteCluster c in clusters)
        {
            if (c.gotHitInThisMove)
            {
                c.gotHitInThisMove = false;
            }
            else
            {
                // Spawn new Parasite
                Debug.Log("Spawn new Parasite");
                List<Tile> parasiteTiles = new List<Tile>();
                foreach (var p in c.parasites)
                {
                    parasiteTiles.Add(p.holder);
                }

                List<Tile> outlineTiles = new List<Tile>();
                foreach (var parasiteTile in parasiteTiles)
                {
                    foreach (var neighborTile in GameBoard.Instance.NeighborTiles(parasiteTile))
                    {
                        if(neighborTile.state == TileState.Empty && !parasiteTiles.Contains(neighborTile))
                        {
                            outlineTiles.Add(neighborTile);
                        }
                    }
                }

                if(outlineTiles.Count > 0)
                {
                    Tile target = outlineTiles[Random.Range(0, outlineTiles.Count)];
                    var neighbors = GameBoard.Instance.NeighborTiles(target);
                    neighbors.RemoveAll(o => !parasiteTiles.Contains(o));
                    Tile origin = neighbors[Random.Range(0, neighbors.Count)];

                    target.AddParasite(c.name, origin);
                }
            }
        }
    }
}

[System.Serializable]
public class ParasiteCluster
{
    public string name;
    public List<Parasite> parasites;
    public bool gotHitInThisMove;

    public ParasiteCluster(string name, List<Parasite> parasites, bool gotHitInThisMove)
    {
        this.name = name;
        this.parasites = parasites;
        this.gotHitInThisMove = gotHitInThisMove;
    }
}
