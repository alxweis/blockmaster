using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class WindowManager : Singleton<WindowManager>
{
    public CanvasGroup background;
    public Transform container;
    List<WindowData> windowDatas;

    void Awake()
    {
        windowDatas = new List<WindowData>();
        Scene curScene = GScene.CurScene();
        foreach (WindowData data in GWindow.WindowList().windows)
        {
            if(data.exlusiveScene == curScene || data.exlusiveScene == Scene.None)
            {
                windowDatas.Add(data);
            }
        }
    }

    public Window Activate(string name, WindowIntention intention = WindowIntention.None)
    {
        if (!windowDatas.Exists(o => o.name == name))
        {
            GLog.LogError("Window '" + name + "' not found.");
            return null;
        }

        if (name != "Info" && name != "GoalIntro")
        {
            foreach (Window child in GetComponentsInChildren<Window>())
            {
                if(child.GetName() == name)
                {
                    return null;
                }
            }
        }

        WindowData data = windowDatas.Find(o => o.name == name);

        if(WindowCount() > 0)
        {
            container.GetChild(WindowCount() - 1).GetComponent<Window>().Hide();
        }
        else
        {
            OpenBackground();
        }

        var win = Instantiate(data.prefab, container, false);
        win.SetName(data.name);
        win.transform.SetAsLastSibling();
        win.Show();
        win.SetIntention(intention);

        InputManager.Instance.Unlock();

        return win;
    }
    public void ActivateImmediate(string name)
    {
        Activate(name);
    }

    public void ShowInfo(string title, string content)
    {
        if (title == "" || content == "")
        {
            return;
        }

        Info info = Activate("Info").GetComponent<Info>();
        info.title.text = title.ToUpper();
        info.content.text = content;
    }

    public int WindowCount()
    {
        return container.childCount;
    }

    public void OpenBackground()
    {
        background.gameObject.SetActive(true);
        background.DOFade(1f, 0.03f);
    }
    public void CloseBackground()
    {
        background.DOFade(0f, 0.05f).OnComplete(() => { background.gameObject.SetActive(false); }); ;
    }

    public void CloseWindow()
    {
        container.GetChild(WindowCount() - 1).GetComponent<Window>().Deactivate();
    }
}
