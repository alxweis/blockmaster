using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class GNotify
{
    static string FileName()
    {
        return Application.persistentDataPath + "/notifies.txt";
    }

    public static void AddNotifyToStorage(NotifyRaw nr)
    {
        var storage = GetNotifyStorage();
        if (storage.notifies == null) storage.notifies = new List<NotifyRaw>();

        if (storage.notifies.Exists(o => o.id == nr.id))
        {
            int i = storage.notifies.FindIndex(o => o.id == nr.id);
            storage.notifies[i] = nr;
        }
        else
        {
            storage.notifies.Add(nr);
        }

        SaveNotifyStorage(storage);
    }
    public static void RemoveNotifyFromStorage(string id)
    {
        var storage = GetNotifyStorage();
        if (storage.notifies != null)
        {
            if (!storage.notifies.Exists(o => o.id == id)) return;
            NotifyRaw nr = storage.notifies.Find(o => o.id == id);
            storage.notifies.Remove(nr);
            SaveNotifyStorage(storage);
        }
    }

    static void SaveNotifyStorage(NotifyStorage storage)
    {
        string json = JsonUtility.ToJson(storage);
        File.WriteAllText(FileName(), json);
    }

    public static NotifyRaw GetNotifyRaw(string id)
    {
        if (File.Exists(FileName()))
        {
            string json = File.ReadAllText(FileName());
            NotifyStorage storage = JsonUtility.FromJson<NotifyStorage>(json);
            if(storage.notifies.Exists(o => o.id == id))
            {
                return storage.notifies.Find(o => o.id == id);
            }
        }
        return null;
    }
    public static NotifyStorage GetNotifyStorage()
    {
        if (File.Exists(FileName()))
        {
            string json = File.ReadAllText(FileName());
            NotifyStorage storage = JsonUtility.FromJson<NotifyStorage>(json);
            return storage;
        }
        return new NotifyStorage();
    }
}

[System.Serializable]
public class NotifyStorage
{
    public List<NotifyRaw> notifies;
}

[System.Serializable]
public class NotifyRaw
{
    public string id;
    public List<NotifyReason> reasons;

    public NotifyRaw(string id, List<NotifyReason> reasons)
    {
        this.id = id;
        this.reasons = reasons;
    }
}