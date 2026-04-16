using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputManager : Singleton<InputManager>
{
    [SerializeField] GameObject block;
    int runningActions;

    public void Lock(float time = 0f)
    {
        //if (!CanInput()) return;
        EventSystem.current.SetSelectedGameObject(null);
        StartCoroutine(CLock(true, time));
    }

    public void Unlock(float time = 0f)
    {
        //if (CanInput()) return;
        StartCoroutine(CLock(false, time));
    }

    public bool CanInput()
    {
        return !block.activeSelf;
    }

    IEnumerator CLock(bool isLocked, float time)
    {
        yield return new WaitForSeconds(time);
        block.SetActive(isLocked);
    }

    public void AddRunningAction()
    {
        runningActions++;
    }
    public void RemoveRunningAction()
    {
        runningActions--;
    }
    public bool NoActionsRun()
    {
        return runningActions == 0;
    }
}
