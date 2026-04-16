using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class GChestStorage
{
    public static ChestStorage storage { get { return GameManager.Instance.chestStorage; } set { GameManager.Instance.chestStorage = value; } }

    static string FileName()
    {
        return Application.persistentDataPath + "/cheststorage.txt";
    }

    public static void AddChestToStorage(ChestBonus bonus, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (storage.chestBonuses == null) storage.chestBonuses = new List<ChestBonus>();
            storage.chestBonuses.Add(bonus);
        }
        if(amount > 0) UpdateChestStorage();
    }
    public static void RemoveChestFromStorage(string id)
    {
        if (storage.chestBonuses != null)
        {
            ChestBonus bonus = storage.chestBonuses.Find(o => o.id == id);
            storage.chestBonuses.Remove(bonus);
            UpdateChestStorage();
        }
    }
    public static void RemoveAllChestsFromStorage()
    {
        storage.chestBonuses = new List<ChestBonus>();
        UpdateChestStorage();
    }

    public static void LoadChestStorage()
    {
        if (File.Exists(FileName()))
        {
            string json = File.ReadAllText(FileName());
            storage = JsonUtility.FromJson<ChestStorage>(json);
        }
        else
        {
            storage = new ChestStorage();
        }
    }
    public static void SaveChestStorage()
    {
        if (storage == null || storage.chestBonuses == null) return;

        storage.chestBonuses.RemoveAll(o => o == null || o.type == ChestType.None || string.IsNullOrEmpty(o.id));

        string json = JsonUtility.ToJson(storage);
        File.WriteAllText(FileName(), json);
    }

    static void UpdateChestStorage()
    {
        if (GScene.CurScene() == Scene.Home && ChestStorageManager.Instance.InChestStorage())
        {
            ChestStorageManager.Instance.UpdateStorage();
        }
        else
        {
            SetUpdateChestStorage(true);
        }
    }

    public static bool IsUpdateChestStorage()
    {
        return PlayerPrefs.GetInt("updatecheststorage", 0) == 1 ? true : false;
    }
    public static void SetUpdateChestStorage(bool value)
    {
        PlayerPrefs.SetInt("updatecheststorage", value ? 1 : 0);
    }

    public static ChestBonus GetChestBonus(string id)
    {
        return storage.chestBonuses.Find(o => o.id == id);
    }

    public static int ChestCount()
    {
        var cbs = storage.chestBonuses;
        return cbs == null ? 0 : cbs.Count;
    }
}
