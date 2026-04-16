using UnityEngine;

public class DontDestroyOnLoad : MonoBehaviour
{
    static bool created;

    void Awake()
    {
        if (!created)
        {
            DontDestroyOnLoad(gameObject);
            created = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
