using TMPro;
using UnityEngine;

public class LiveStorageManager : Singleton<LiveStorageManager>
{
    [SerializeField] Transform container;
    [SerializeField] LiveBonusButton liveBonusButtonPrefab;
    [SerializeField] GameObject emptyStoragePrefab, overflowStoragePrefab;
    GameObject emptyStorageInstance, overflowStorageInstance;
    public bool firstEnable;
    public int maxDisplayedLiveBonuses;

    public void UpdateStorage()
    {
        foreach (LiveBonusButton lbb in container.GetComponentsInChildren<LiveBonusButton>())
        {
            Destroy(lbb.gameObject);
        }
        if (emptyStorageInstance != null)
        {
            Destroy(emptyStorageInstance);
            emptyStorageInstance = null;
        }
        if (overflowStorageInstance != null)
        {
            Destroy(overflowStorageInstance);
            overflowStorageInstance = null;
        }

        var storage = GLiveStorage.GetLiveStorage();
        if (storage.liveBonuses == null || storage.liveBonuses.Count == 0)
        {
            if (emptyStorageInstance == null)
            {
                emptyStorageInstance = Instantiate(emptyStoragePrefab, container, false);
                emptyStorageInstance.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "No lives in storage...";
            }
        }
        else
        {
            for (int i = 0; i < storage.liveBonuses.Count; i++)
            {
                if (i == maxDisplayedLiveBonuses && storage.liveBonuses.Count > maxDisplayedLiveBonuses)
                {
                    if (overflowStorageInstance == null)
                    {
                        overflowStorageInstance = Instantiate(overflowStoragePrefab, container, false);
                    }
                    overflowStorageInstance.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = (storage.liveBonuses.Count - i).ToString() + " more lives...";
                    break;
                }

                var clone = Instantiate(liveBonusButtonPrefab, container, false);

                LiveBonus bonus = storage.liveBonuses[i];
                clone.id = bonus.id;
                clone.mainText.text = bonus.mainText;
                if (bonus.subText != "")
                {
                    clone.subText.gameObject.SetActive(true);
                    clone.subText.text = bonus.subText;
                }
            }
        }
    }

    public bool InLiveStorage()
    {
        return container.gameObject.activeInHierarchy;
    }
}
