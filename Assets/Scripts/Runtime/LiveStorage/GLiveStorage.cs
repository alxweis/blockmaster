using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class GLiveStorage
{
    static string FileName()
    {
        return Application.persistentDataPath + "/livestorage.txt";
    }

    public static LiveBonus ExtraLive()
    {
        return new LiveBonus("Extra-Live", "Free bonus live!");
    }

    public static void AddLiveToStorage(LiveBonus bonus, int amount)
    {
        var storage = GetLiveStorage();
        for (int i = 0; i < amount; i++)
        {
            if (storage.liveBonuses == null) storage.liveBonuses = new List<LiveBonus>();
            storage.liveBonuses.Add(bonus);
        }
        SaveLiveStorage(storage);
    }
    public static void RemoveLiveFromStorage(string id)
    {
        var storage = GetLiveStorage();
        if (storage.liveBonuses != null)
        {
            LiveBonus bonus = storage.liveBonuses.Find(o => o.id == id);
            storage.liveBonuses.Remove(bonus);
            SaveLiveStorage(storage);
        }
    }
    public static void RemoveAllLivesFromStorage()
    {
        var storage = GetLiveStorage();
        storage.liveBonuses = new List<LiveBonus>();
        SaveLiveStorage(storage);
    }

    static void SaveLiveStorage(LiveStorage storage)
    {
        storage.liveBonuses.RemoveAll(o => o == null || string.IsNullOrEmpty(o.id));

        string json = JsonUtility.ToJson(storage);
        File.WriteAllText(FileName(), json);

        if (GScene.CurScene() == Scene.Home && LiveStorageManager.Instance.InLiveStorage())
        {
            LiveStorageManager.Instance.UpdateStorage();
        }
        else
        {
            SetUpdateLiveStorage(true);
        }
    }

    public static bool IsUpdateLiveStorage()
    {
        return PlayerPrefs.GetInt("updatelivestorage", 0) == 1 ? true : false;
    }
    public static void SetUpdateLiveStorage(bool value)
    {
        PlayerPrefs.SetInt("updatelivestorage", value ? 1 : 0);
    }

    public static LiveBonus GetLiveBonus(string id)
    {
        if (File.Exists(FileName()))
        {
            string json = File.ReadAllText(FileName());
            LiveStorage liveStorage = JsonUtility.FromJson<LiveStorage>(json);
            return liveStorage.liveBonuses.Find(o => o.id == id);
        }
        return null;
    }
    public static LiveStorage GetLiveStorage()
    {
        if (File.Exists(FileName()))
        {
            string json = File.ReadAllText(FileName());
            LiveStorage storage = JsonUtility.FromJson<LiveStorage>(json);
            return storage;
        }
        return new LiveStorage();
    }
}
