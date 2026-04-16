using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GoalDisplay : MonoBehaviour
{
    string goalName;
    int fixedGoalAmount, visualGoalAmount, lastFixedGoalAmount;
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] GameObject checkMark;
    bool fixedCheck, visualCheck;

    public void SetName(string name)
    {
        goalName = name;
    }
    public void SetIcon(Sprite sprite)
    {
        icon.sprite = sprite;
    }
    public void SetAmount(int n)
    {
        lastFixedGoalAmount = n;
        fixedGoalAmount = n;
        visualGoalAmount = n;
        text.text = n.ToString();
    }

    public void SetAmountByTotal(int amount, int total)
    {
        if(amount == total)
        {
            SetCheckMark(true);
        }
        else
        {
            text.text = amount.ToString() + "/" + total.ToString();
        }
    }

    void SetCheckMark(bool b)
    {
        visualCheck = b;
        checkMark.SetActive(b);
        text.gameObject.SetActive(!b);
    }

    public void UpdateStatus()
    {
        StartCoroutine(CFixVisDecreaseError());
        lastFixedGoalAmount = fixedGoalAmount;
    }
    IEnumerator CFixVisDecreaseError()
    {
        yield return new WaitUntil(() => GameBoard.Instance.NoActionsRun() && InputManager.Instance.NoActionsRun());

        if(visualGoalAmount != fixedGoalAmount)
        {
            GLog.LogError("Goaldisplay '" + goalName + "' error: visualGoalAmount=" + visualGoalAmount.ToString()
                + " should be equal to fixedGoalAmount=" + fixedGoalAmount.ToString() + " (will be corrected)!");
            VisDecrease(visualGoalAmount - fixedGoalAmount);
        }
    }

    public void PreDecrease(int amount)
    {
        if (amount == 0 || fixedGoalAmount == 0) return;

        fixedGoalAmount = Mathf.Max(0, fixedGoalAmount - amount);
        fixedCheck = fixedGoalAmount == 0;
    }
    public void VisDecrease(int amount)
    {
        if (amount == 0 || visualGoalAmount == 0) return;

        visualGoalAmount = Mathf.Max(fixedGoalAmount, visualGoalAmount - amount);
        text.text = visualGoalAmount.ToString();

        if (!visualCheck && fixedGoalAmount == 0)
        {
            SetCheckMark(true);
        }

        //if(goalName != "match") AudioManager.Instance.PlaySound(goalName);
        if(amount > 0) ParticleManager.Instance.EmitParticles(GParticles.Particles(), transform.position);
    }
    public void Decrease(int amount)
    {
        if (amount == 0) return;
        PreDecrease(amount);
        VisDecrease(amount);
    }

    public int GetGoalAmount()
    {
        return fixedGoalAmount;
    }
    public string GetName()
    {
        return goalName;
    }
    public bool IsChecked()
    {
        return fixedCheck;
    }

    public int GetDecreasedAmount()
    {
        return lastFixedGoalAmount - fixedGoalAmount;
    }
}
