using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class Tile : MonoBehaviour, IPointerClickHandler, FadeBehaviour
{
    [HideInInspector] public Transform itemHolder;
    [HideInInspector] public SpriteRenderer highlight;
    [HideInInspector] public TileEffects effects;
    public Vector2 pos;
    public TileState state;
    Sprite fill;
    Sequence suggestSeq;
    public Tile parent;
    List<Tile> children;
    List<HitInfo> hitInfos;

    public void OnPointerClick(PointerEventData eventData)
    {
        SelectedLevelBooster booster = LevelBoosterManager.Instance.GetSelectedBooster();
        Vector2 parentPos = parent != null ? parent.pos : pos;
        if (booster != SelectedLevelBooster.None && GameBoard.Instance.grid.Find(o => o.pos == parentPos).itemHolder.childCount > 0)
        {
            if (booster == SelectedLevelBooster.Flash)
            {
                GBooster.RemoveFlash();
                GameBoard.Instance.FlashBooster(pos);
            }
            else if (booster == SelectedLevelBooster.Rocket)
            {
                GBooster.RemoveRocket();
                GameBoard.Instance.RocketBooster(pos);
            }
            else if (booster == SelectedLevelBooster.Hammer)
            {
                GBooster.RemoveHammer();
                GameBoard.Instance.HammerBooster(pos);
            }
            LevelManager.Instance.AddUsedLevelBoosterAmount();
        }
    }

    public void Init(string[] itemNames)
    {
        children = new List<Tile>();
        hitInfos = new List<HitInfo>();
        transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = GConfig.Config().tileBackground;
        transform.GetChild(0).GetComponent<SpriteRenderer>().color = GConfig.Config().defaultThemeColor;

        foreach (string itemName in itemNames)
        {
            if (itemName != "" && itemName != "placeholder")
            {
                AddItem(itemName, false);
            }
        }
    }

    /*public void AddItem(string itemName, bool snap = false)
    {
        if (itemName != "")
        {
            Item item = GItem.Item(itemName);
            ItemGroup goal = item.Group();
            var go = Instantiate(item.prefab, itemHolder, false);
            go.GetComponent<ItemBehaviour>().item = item;
            go.GetComponent<ItemBehaviour>().lives = item.TotalLives();
            go.GetComponent<ItemBehaviour>().holder = this;

            var gd = GoalManager.Instance.GoalDis(item.groupName);
            if (gd != null) gd.Decrease(-1);

            if (goal.forceToFilled)
            {
                state = TileState.Filled;
            }
            if (goal.name == "block")
            {
                fill = item.icon;
            }

            if (snap)
            {
                return;
            }

            // Animation
            float dur = 0.25f;

            Color tmp = go.GetComponent<SpriteRenderer>().material.color;
            tmp.a = 0f;
            go.GetComponent<SpriteRenderer>().material.color = tmp;
            go.transform.localScale = Vector2.one * 2f;
            //SoftMask mask = Fade.Instance.AddCircleMask(transform.position, Vector2.one * 1.25f);

            AudioManager.Instance.PlaySound("additem");

            go.GetComponent<SortingGroup>().sortingLayerName = "TileEffects";
            Sequence s = DOTween.Sequence();
            s
                .Append(go.GetComponent<SpriteRenderer>().material.DOFade(1f, dur))
                .Append(go.transform.DOScale(Vector2.one, dur))
                .OnComplete(() =>
                {
                    //effects.PlayNewItemStars();
                    ParticleManager.Instance.SpawnParticles(GParticles.NewItemParticles(), transform.position);
                    effects.ring.Play(1.5f);
                    go.GetComponent<SortingGroup>().sortingLayerName = "TileContent";
                    //Fade.Instance.RemoveMask(mask);
                });
            s.Play();
        }
    }*/

    public ItemBehaviour AddItem(string itemName, bool addToGoalDis = true)
    {
        if (itemName == "") return null;
        Item item = GItem.Item(itemName);
        ItemGroup group = item.Group();
        var itemInstance = Instantiate(item.prefab, itemHolder, false).GetComponent<ItemBehaviour>();

        if (item.size != Vector2Int.one)
        {
            itemInstance.transform.localScale = Vector2.one * item.size;
            itemInstance.transform.localPosition = new Vector2(item.size.x - 1f, 1f - item.size.y) * 0.5f;
            for (int i = 0; i < item.size.x; i++)
            {
                for (int j = 0; j < item.size.y; j++)
                {
                    if (i == 0 && j == 0) continue;
                    Tile child = GameBoard.Instance.grid.Find(o => o.pos.x == pos.x + i && o.pos.y == pos.y + j);
                    child.parent = this;
                    AddChild(child);
                    if (group.forceToFilled)
                    {
                        child.state = TileState.Filled;
                    }
                }
            }
        }

        itemInstance.item = item;
        itemInstance.lives = item.TotalLives();
        itemInstance.holder = this;

        if (addToGoalDis)
        {
            var gd = GoalManager.Instance.GoalDis(item.groupName);
            if (gd != null) gd.Decrease(-1);
        }

        if (GameBoard.Instance.GetComponent<ParasiteManager>() == null && itemInstance.GetComponent<Parasite>() != null)
        {
            GameBoard.Instance.gameObject.AddComponent<ParasiteManager>();
        }

        if (group.forceToFilled)
        {
            state = TileState.Filled;
        }
        if (group.name == "block")
        {
            fill = item.icon;
        }
        return itemInstance;
    }

    public void AddParasite(string parasiteName, Tile origin)
    {
        var itemInstance = AddItem(parasiteName);

        float dur = 0.15f;

        Color tmp = itemInstance.GetComponent<SpriteRenderer>().material.color;
        tmp.a = 0f;
        itemInstance.GetComponent<SpriteRenderer>().material.color = tmp;
        itemInstance.transform.position = origin.transform.position;
        itemInstance.transform.localScale = Vector2.one * 0.5f;
        itemInstance.GetComponent<SortingGroup>().sortingOrder--;
        AudioManager.Instance.PlaySound(parasiteName.ToLower() + "_spawn");

        Sequence s = DOTween.Sequence();
        s
            .Append(itemInstance.GetComponent<SpriteRenderer>().material.DOFade(1f, dur))
            .Join(itemInstance.transform.DOScale(Vector2.one, dur))
            .Join(itemInstance.transform.DOMove(transform.position, dur))
            .OnComplete(() =>
            {
                itemInstance.GetComponent<SortingGroup>().sortingOrder++;
                string parasiteName = itemInstance.item.groupName.UppercaseFirst();
                Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/" + parasiteName + "/Spawn_" + parasiteName), transform.position, Quaternion.identity);
            });
        s.Play();
    }

    public void Highlight(Sprite sprite)
    {
        highlight.sprite = sprite;
        highlight.gameObject.SetActive(true);
    }
    public void StopHighlight()
    {
        highlight.sprite = null;
        highlight.gameObject.SetActive(false);
        if(suggestSeq != null)
        {
            suggestSeq.Kill();
        }
    }

    public void ContentHighlight(Sprite sprite)
    {
        if (itemHolder.childCount > 0)
        {
            Transform highlightedItem = itemHolder.GetChild(0);
            if (highlightedItem.GetComponent<Block>())
            {
                highlightedItem.GetComponent<SpriteRenderer>().sprite = sprite;
            }
            highlightedItem.GetComponent<SpriteRenderer>().material.SetFloat("_Intensity", 1.2f);
        }
    }
    public void StopContentHighlight()
    {
        if (itemHolder.childCount > 0)
        {
            Transform highlightedItem = itemHolder.GetChild(0);
            if (highlightedItem.GetComponent<Block>())
            {
                highlightedItem.GetComponent<SpriteRenderer>().sprite = fill;
            }
            highlightedItem.GetComponent<SpriteRenderer>().material.SetFloat("_Intensity", 1f);
        }
    }

    public void PreHit(Vector2 hitDir, int amount = 1)
    {
        if(parent != null)
        {
            if (parent.IsHit(hitDir, pos))
            {
                parent.AddHitInfo(pos, hitDir);
                parent.PreItemHit(amount);
            }
            return;
        }

        if (IsHit(hitDir, pos))
        {
            AddHitInfo(pos, hitDir);
            PreItemHit(amount);
        }
    }
    public void PreItemHit(int amount = 1)
    {
        //Debug.Log("Pre hitted: " + pos);

        if (itemHolder.childCount > 0)
        {
            int destroyedItemCount = 0;
            ItemBehaviour[] ibs = itemHolder.GetComponentsInChildren<ItemBehaviour>();

            foreach (ItemBehaviour ib in ibs)
            {
                if (!ib.visDestroyed && ib.item.Group().isShield)
                {
                    ibs = new ItemBehaviour[] { ib };
                    break;
                }
            }

            foreach (ItemBehaviour ib in ibs)
            {
                if (ib.visDestroyed || ib.preDestroyed) continue;

                ib.PreHit(amount);

                GoalDisplay gd = GoalManager.Instance.GoalDis(ib.item.groupName);
                if (gd != null)
                {
                    gd.PreDecrease(amount);
                }

                if (ib.item.Group().isUnbreakable) continue;

                ib.lives -= amount;
                if (ib.preDestroyed) destroyedItemCount++;
            }

            if (itemHolder.childCount == destroyedItemCount)
            {
                state = TileState.Empty;
                SetChildrenTileState(TileState.Empty);
                if (parent != null) parent.SetChildrenTileState(TileState.Empty);
            }
        }
    }

    public void VisHit(Color color, Vector2 hitDir, int amount = 1)
    {
        PlayEffects(color, hitDir);

        if (parent != null)
        {
            if (parent.ContainsHitInfo(pos, hitDir))
            {
                parent.RemoveHitInfo(pos, hitDir);
                parent.VisItemHit(amount);
            }
            return;
        }

        if (ContainsHitInfo(pos, hitDir))
        {
            RemoveHitInfo(pos, hitDir);
            VisItemHit(amount);
        }
    }
    public void VisItemHit(int amount = 1)
    {
        //Debug.Log("Visual Item Hit: " + pos);

        if (itemHolder.childCount > 0)
        {
            ItemBehaviour[] ibs = itemHolder.GetComponentsInChildren<ItemBehaviour>();

            foreach (ItemBehaviour ib in ibs)
            {
                if (!ib.visDestroyed && ib.item.Group().isShield)
                {
                    ibs = new ItemBehaviour[] { ib };
                    break;
                }
            }

            foreach (ItemBehaviour ib in ibs)
            {
                if (ib.visDestroyed) continue;

                if (ib.preDestroyed)
                {
                    ib.visDestroyed = true;
                    hitInfos.Clear();
                    RemoveParentFromChildren();
                    children.Clear();
                    if (parent != null) parent.RemoveParentFromChildren();
                    parent = null;
                }

                GoalDisplay gd = GoalManager.Instance.GoalDis(ib.item.groupName);
                if (gd != null && ib.item.Group().Type() != GroupType.Emitter)
                {
                    gd.VisDecrease(amount);
                }

                ib.VisHit(amount);
                if (ib.item.groupName != "block" && ib.item.groupName != "booster") AudioManager.Instance.PlaySound(ib.item.groupName);
            }
        }
        StopContentHighlight();
    }
    public void PlayEffects(Color color, Vector2 hitDir)
    {
        effects.laserBeam.Play(color, hitDir);
        effects.PlayLights();

        if (itemHolder.childCount > 0 || parent != null || (parent == null && !ContainsHitInfo(pos, hitDir)))
        {
            effects.PlaySparkles();
            effects.ring.Play();
        }
    }

    public void Hit(Color color, Vector2 hitDir, int amount = 1)
    {
        if (parent != null)
        {
            parent.Hit(color, hitDir, amount);
            return;
        }

        foreach (Tile child in children)
        {
            child.PlayEffects(color, hitDir);
        }

        PreHit(hitDir, amount);
        VisHit(color, hitDir, amount);
    }

    #region Hit Info
    public bool IsHit(Vector2 hitDir, Vector2 pos)
    {
        if (hitDir == Vector2.left)
        {
            return !hitInfos.Exists(o => o.pos.x == pos.x && o.pos.y < pos.y);
        }
        else if (hitDir == Vector2.right)
        {
            return !hitInfos.Exists(o => o.pos.x == pos.x && o.pos.y > pos.y);
        }
        else if (hitDir == Vector2.up)
        {
            return !hitInfos.Exists(o => o.pos.y == pos.y && o.pos.x < pos.x);
        }
        else if (hitDir == Vector2.down)
        {
            return !hitInfos.Exists(o => o.pos.y == pos.y && o.pos.x > pos.x);
        }
        else if (hitDir == Vector2.zero)
        {
            return !hitInfos.Exists(o => o.pos == pos);
        }
        return false;
    }
    public void AddHitInfo(Vector2 pos, Vector2 dir)
    {
        hitInfos.Add(new HitInfo(pos, dir));
    }
    public void PrintHitInfos()
    {
        string s = "";
        foreach (var hi in hitInfos)
        {
            s += "(Pos: " + hi.pos + " - Dir: " + hi.dir + "), ";
        }
        Debug.Log(s);
    }
    public bool ContainsHitInfo(Vector2 pos, Vector2 dir)
    {
        return hitInfos.Contains(new HitInfo(pos, dir));
    }
    public void RemoveHitInfo(Vector2 pos, Vector2 dir)
    {
        hitInfos.Remove(new HitInfo(pos, dir));
    }
    #endregion

    #region Children Parent
    void AddChild(Tile child)
    {
        children.Add(child);
    }
    bool ContainsChild(Tile child)
    {
        return children.Contains(child);
    }
    void RemoveChild(Tile child)
    {
        children.Remove(child);
    }

    public void SetChildrenTileState(TileState state)
    {
        foreach (Tile child in children) child.state = state;
    }
    public void RemoveParentFromChildren()
    {
        foreach (Tile childs in children) childs.parent = null;
    }
    #endregion

    public void OnPlace()
    {
        if (itemHolder.childCount > 0)
        {
            ItemBehaviour[] ibs = itemHolder.GetComponentsInChildren<ItemBehaviour>();
            foreach (ItemBehaviour ib in ibs)
            {
                ib.OnMove();
            }
        }
    }

    public void Suggest()
    {
        Sprite sprite = Resources.Load<Sprite>("Art/Suggest");
        suggestSeq = GTile.PulseFade(highlight, 1f);
        Highlight(sprite);
    }

    public void Fill(Transform tr, bool snap = false)
    {
        tr.SetParent(itemHolder, true);
        fill = tr.GetComponent<SpriteRenderer>().sprite;
        state = TileState.Filled;

        Sequence seq = DOTween.Sequence();
        seq
            .Append(tr.DOLocalMove(Vector2.zero, GConfig.Config().lerpDuration))
            .Join(tr.DOScale(Vector2.one, GConfig.Config().lerpDuration))
            .OnComplete(() =>
            {
                StopHighlight();
                tr.GetComponent<SortingGroup>().sortingLayerName = "TileContent";
                tr.GetComponent<SortingGroup>().sortingOrder = 0;
            });

        seq.Play();

        if (snap)
        {
            seq.Complete();
        }
    }

    public void DestroyItemsByGroup(List<string> groups)
    {
        foreach (ItemBehaviour instance in itemHolder.GetComponentsInChildren<ItemBehaviour>())
        {
            if (groups.Contains(instance.item.groupName))
            {
                state = TileState.Empty;
                instance.visDestroyed = true;
                instance.Destroy();
            }
        }
    }

    public void FadeIn()
    {
        GetComponent<SortingGroup>().FadeIn();
    }

    public void FadeOut()
    {
        GetComponent<SortingGroup>().FadeOut();
    }
}
