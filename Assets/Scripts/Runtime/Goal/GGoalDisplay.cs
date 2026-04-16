using UnityEngine;

public static class GGoalDisplay
{
    public static GameObject GoalDisplay()
    {
        return Resources.Load<GameObject>("Prefabs/UI/GoalDisplay");
    }
}
