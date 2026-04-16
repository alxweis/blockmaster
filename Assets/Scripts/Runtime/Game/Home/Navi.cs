using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Navi : Singleton<Navi>
{
    [SerializeField] List<NaviElement> naviElements;
    Menu currentMenu = Menu.None;

    void Awake()
    {
        SwitchMenu(Menu.Play);
    }

    public void SwitchMenu(Menu next)
    {
        if(next == currentMenu)
        {
            return;
        }

        if (currentMenu != Menu.None)
        {
            BarMenu(currentMenu).SetActive(false);
            BarToggle(currentMenu).GetComponent<Animator>().SetTrigger("Close");
            BarToggle(currentMenu).isOn = false;
            BarButton(currentMenu).gameObject.SetActive(false);

            OnMenuExit(currentMenu);
        }

        BarMenu(next).SetActive(true);
        BarToggle(next).GetComponent<Animator>().SetTrigger("Open");
        BarToggle(next).isOn = true;
        BarButton(next).gameObject.SetActive(true);

        currentMenu = next;
        OnMenuEnter(currentMenu);
    }
    public void SwitchMenu(int next)
    {
        SwitchMenu((Menu)next);
    }

    void OnMenuEnter(Menu menu)
    {
        StartCoroutine(EOnMenuEnter(menu));
        OnEnteredMenu();
    }
    IEnumerator EOnMenuEnter(Menu menu)
    {
        yield return new WaitForEndOfFrame();
        BarElement(menu).GetNotifyMark().Remove(NotifyReason.ClickHere);
    }
    public void OnEnteredMenu()
    {
        if (currentMenu == Menu.Lives)
        {
            BarMenu(currentMenu).transform.GetChild(0).GetChild(0).GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;

            if (GLiveStorage.IsUpdateLiveStorage() || !LiveStorageManager.Instance.firstEnable)
            {
                GLiveStorage.SetUpdateLiveStorage(false);
                LiveStorageManager.Instance.firstEnable = true;
                LiveStorageManager.Instance.UpdateStorage();
            }
        }
        else if (currentMenu == Menu.Shop)
        {
            BarMenu(currentMenu).transform.GetChild(0).GetChild(0).GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
        }
        else if (currentMenu == Menu.Play)
        {
            PlayMenu.Instance.ResetMenu();
        }
    }
    void OnMenuExit(Menu menu)
    {

    }

    public Menu GetCurMenu()
    {
        return currentMenu;
    }

    public NaviElement Find(string id)
    {
        bool b = naviElements.Exists(o => o.id == id);
        if (b)
        {
            return naviElements.Find(o => o.id == id);
        }
        GLog.LogError("Can't find navElement with id " + id);
        return null;
    }

    public NaviElement BarElement(Menu menu)
    {
        return Find(menu.ToString().ToLower() + "_toggle");
    }
    public Toggle BarToggle(Menu menu)
    {
        return BarElement(menu).instance.GetComponent<Toggle>();
    }
    public Button BarButton(Menu menu)
    {
        return BarToggle(menu).GetComponentInChildren<Button>(true);
    }
    public GameObject BarMenu(Menu menu)
    {
        return Find(menu.ToString().ToLower() + "_menu").instance;
    }
}

[System.Serializable]
public class NaviElement
{
    public string id;
    public GameObject instance;

    public NotifyMark GetNotifyMark()
    {
        return instance.transform.GetComponentInChildren<NotifyMark>();
    }
}

public enum Menu
{
    None = -1,
    Play = 0,
    Shop = 1,
    Lives = 2
};