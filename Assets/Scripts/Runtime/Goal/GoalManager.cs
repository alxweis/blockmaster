using System.Collections.Generic;
using UnityEngine;

public class GoalManager : Singleton<GoalManager>
{
    [SerializeField] GoalInfo goalInfo;
    [SerializeField] Transform goalContainer;
    GameObject goalDisplay;
    List<GoalDisplay> goalDisplays;
    int totalGoalAmount;
    List<ItemGroup> allGroups;

    public void Init()
    {
        goalDisplay = GGoalDisplay.GoalDisplay();
        ItemGroupDict goalDict = LevelManager.Instance.Level().groupDict;
        goalDisplays = new List<GoalDisplay>();
        allGroups = new List<ItemGroup>();

        foreach (string name in goalDict.Keys)
        {
            var group = GItemGroup.Group(name);
            allGroups.Add(group);
            if (!group.isGoal) continue;

            GoalDisplay clone = Instantiate(goalDisplay, goalContainer, false).GetComponent<GoalDisplay>();
            clone.SetName(name);
            clone.SetIcon(group.icon);
            clone.SetAmount(goalDict[name]);
            totalGoalAmount += goalDict[name];
            goalDisplays.Add(clone);
        }

        goalInfo.Init(goalDisplays);
    }

    public GoalDisplay GoalDis(string name)
    {
        return goalDisplays.Find(o => o.GetName() == name);
    }

    public bool IsWin()
    {
        if (goalDisplays != null && goalDisplays.Count > 0)
        {
            foreach (GoalDisplay gd in goalDisplays)
            {
                if (!gd.IsChecked())
                {
                    return false;
                }
            }
            return true;
        }
        return false;
    }

    public int TotalGoalAmount()
    {
        return totalGoalAmount;
    }

    public List<GoalDisplay> GetGoalDisplays()
    {
        return goalDisplays;
    }

    public List<ItemGroup> AllGroups()
    {
        return allGroups;
    }
}
