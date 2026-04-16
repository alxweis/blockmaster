using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseButton : Singleton<PauseButton>
{
    public void OnPause()
    {
        WindowManager.Instance.Activate("Pause");
    }

    public void EnableButton()
    {
        GetComponent<Button>().interactable = true;
    }
    public void DisableButton()
    {
        GetComponent<Button>().interactable = false;
    }
}
