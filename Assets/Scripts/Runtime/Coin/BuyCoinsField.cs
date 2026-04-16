using UnityEngine;
using UnityEngine.Purchasing;
using TMPro;

public class BuyCoinsField : MonoBehaviour
{
    [SerializeField] CodelessIAPButton iAPButton;
    [SerializeField] TextMeshProUGUI coinText;

    void Start()
    {
        coinText.text = int.Parse(iAPButton.productId.Split(char.Parse("_"))[1]).ToNString();
    }
}
