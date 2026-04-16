using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ChestConfig : ScriptableObject
{
    public int maxChestCount;
    public List<Chest> chests;
}
