using UnityEngine;

public class PlayMenu : Singleton<PlayMenu>
{
    [SerializeField] GameObject menu;
    [SerializeField] GameObject coinWheelMenu;
    [SerializeField] GameObject chestsMenu;

    public void ToggleCoinWheelMenu(bool value)
    {
        if (value)
        {
            Navi.Instance.Find("coinwheel").GetNotifyMark().Remove(NotifyReason.ClickHere);
        }

        menu.SetActive(!value);
        coinWheelMenu.SetActive(value);
    }

    public void ToggleChestsMenu(bool value)
    {
        if (value)
        {
            Navi.Instance.Find("chests").GetNotifyMark().Remove(NotifyReason.ClickHere);
        }

        menu.SetActive(!value);
        chestsMenu.SetActive(value);

        if (value && (GChestStorage.IsUpdateChestStorage() || !ChestStorageManager.Instance.firstEnable))
        {
            GChestStorage.SetUpdateChestStorage(false);
            ChestStorageManager.Instance.firstEnable = true;
            ChestStorageManager.Instance.UpdateStorage();
        }
    }

    public void ResetMenu()
    {
        coinWheelMenu.SetActive(false);
        chestsMenu.SetActive(false);
        menu.SetActive(true);
    }
}
