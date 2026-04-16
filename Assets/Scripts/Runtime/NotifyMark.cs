using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NotifyMark : MonoBehaviour
{
    [SerializeField] string id;
    List<NotifyReason> reasons;

    public TextMeshProUGUI text;
    Animator anim;

    void OnEnable()
    {
        anim = GetComponent<Animator>();

        // Load Data
        var nr = GNotify.GetNotifyRaw(id);
        if (nr != null)
        {
            reasons = nr.reasons;
            UpdateText();
            if (Count() > 0 && !transform.GetChild(0).gameObject.activeSelf)
            {
                anim.SetTrigger("Enable");
            }
        }
        else
        {
            reasons = new List<NotifyReason>();
        }
    }

    public void Add(NotifyReason reason)
    {
        reasons.Add(reason);
        UpdateText();

        if (reasons.Count == 1)
        {
            anim.SetTrigger("Enable");
        }
    }
    public void Remove(NotifyReason reason)
    {
        if (Count() > 0)
        {
            if(!reasons.Exists(o => o == reason)) return;
            reasons.RemoveAll(o => o == reason);
            
            UpdateText();

            if(Count() == 0)
            {
                anim.SetTrigger("Disable");
                transform.GetChild(0).gameObject.SetActive(false);
            }
        }
    }

    void UpdateText()
    {
        text.text = Count() < 10 ? Count().ToString() : "9+";
    }

    int Count()
    {
        return reasons.Count;
    }

    public bool HasReason(NotifyReason reason)
    {
        return reasons.Exists(o => o == reason);
    }

    void OnDisable()
    {
        // Save Data
        if (Count() > 0)
        {
            GNotify.AddNotifyToStorage(new NotifyRaw(id, reasons));
        }
        else
        {
            GNotify.RemoveNotifyFromStorage(id);
        }
    }
}

public enum NotifyReason
{
    ClickHere,
    OpenChest
}