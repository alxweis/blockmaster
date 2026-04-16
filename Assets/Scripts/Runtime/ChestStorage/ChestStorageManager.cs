using System.Linq;
using TMPro;
using UnityEngine;

public class ChestStorageManager : Singleton<ChestStorageManager>
{
    [SerializeField] Transform container;
    [SerializeField] ChestBonusButton chestBonusButtonPrefab;
    [SerializeField] GameObject emptyStoragePrefab;
    GameObject emptyStorageInstance;
    public bool firstEnable;

    public void UpdateStorage()
    {
        var storage = GChestStorage.storage;
        var bonusButtons = container.GetComponentsInChildren<ChestBonusButton>().ToList();

        foreach (ChestBonusButton button in bonusButtons)
        {
            if (!storage.chestBonuses.Exists(o => o.id == button.id))
            {
                Destroy(button.gameObject);
            }
        }

        if (storage.chestBonuses == null || storage.chestBonuses.Count == 0)
        {
            if (emptyStorageInstance == null)
            {
                emptyStorageInstance = Instantiate(emptyStoragePrefab, container, false);
                emptyStorageInstance.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "No chests in storage...";
            }
        }
        else
        {
            if (emptyStorageInstance != null)
            {
                Destroy(emptyStorageInstance);
                emptyStorageInstance = null;
            }

            foreach (var bonus in storage.chestBonuses)
            {
                if (bonusButtons.Exists(o => o.id == bonus.id)) continue;

                var clone = Instantiate(chestBonusButtonPrefab, container, false);

                clone.id = bonus.id;
                clone.type = bonus.type;
                clone.icon.sprite = GChest.Chest(bonus.type).iconClosed;
                clone.mainText.text = bonus.mainText;
                if (bonus.subText != "")
                {
                    clone.subText.gameObject.SetActive(true);
                    clone.subText.text = bonus.subText;
                }
            }
        }
    }

    public bool InChestStorage()
    {
        return container.gameObject.activeInHierarchy;
    }
}
