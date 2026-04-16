using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelBoosterManager : Singleton<LevelBoosterManager>
{
    [SerializeField] SelectedLevelBooster selectedBooster;
    [SerializeField] List<LevelBooster> boosters;

    public SelectedLevelBooster GetSelectedBooster()
    {
        return selectedBooster;
    }
    public void SetSelectedBooster(SelectedLevelBooster booster)
    {
        selectedBooster = booster;
    }

    public LevelBooster GetBooster(SelectedLevelBooster booster)
    {
        return boosters.Find(o => o.selectedBooster == booster);
    }

    public void EnableBoosters()
    {
        foreach (LevelBooster booster in boosters)
        {
            booster.GetComponent<Toggle>().interactable = true;
        }
    }
    public void DisableBoosters()
    {
        foreach (LevelBooster booster in boosters)
        {
            booster.GetComponent<Toggle>().interactable = false;
        }
    }
}
