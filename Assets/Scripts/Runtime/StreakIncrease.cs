using TMPro;
using UnityEngine;

public class StreakIncrease : Window
{
    [SerializeField] TextMeshProUGUI streakText;

    void Start()
    {
        streakText.text = GCalendar.StreakText();
    }
}
