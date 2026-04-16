using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Purchasing;
using UnityEngine.UI;

public class PurchaseButton : MonoBehaviour
{
    [SerializeField] string priceTextPrefix;
    Button button;
    TextMeshProUGUI priceText;
    CodelessIAPButton iAPButton;
    bool isInitialized, isLoading, isNoInternet;
    UnityAction loading, noInternet;

    void Awake()
    {
        button = GetComponent<Button>();
        iAPButton = GetComponent<CodelessIAPButton>();
        priceText = transform.GetChild(0).GetComponent<TextMeshProUGUI>();

        loading = () => InfoPopUpManager.Instance.ShowInfo("Loading...");
        noInternet = () => InfoPopUpManager.Instance.ShowInfo("No internet connection");

        InvokeRepeating("Check", 0f, 1f);
    }

    void Check()
    {
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            if (CodelessIAPStoreListener.initializationComplete)
            {
                if (!isInitialized)
                {
                    button.onClick.RemoveListener(noInternet);
                    button.onClick.RemoveListener(loading);

                    // Init IAP Button
                    switch (iAPButton.productId)
                    {
                        case "coins_800":
                            iAPButton.onPurchaseComplete.AddListener(p => { GameManager.Instance.AddCoins(800, Vector2.zero); });
                            break;
                        case "coins_5000":
                            iAPButton.onPurchaseComplete.AddListener(p => { GameManager.Instance.AddCoins(5000, Vector2.zero); });
                            break;
                        case "coins_12000":
                            iAPButton.onPurchaseComplete.AddListener(p => { GameManager.Instance.AddCoins(12000, Vector2.zero); });
                            break;
                        case "coins_25000":
                            iAPButton.onPurchaseComplete.AddListener(p => { GameManager.Instance.AddCoins(25000, Vector2.zero); });
                            break;
                        case "coins_65000":
                            iAPButton.onPurchaseComplete.AddListener(p => { GameManager.Instance.AddCoins(65000, Vector2.zero); });
                            break;
                        case "coins_140000":
                            iAPButton.onPurchaseComplete.AddListener(p => { GameManager.Instance.AddCoins(140000, Vector2.zero); });
                            break;
                        default:
                            if (iAPButton.onPurchaseComplete.GetPersistentEventCount() == 0)
                            {
                                GLog.LogError("Product id '" + iAPButton.productId + "' has no value.");
                                button.interactable = false;
                            }
                            break;
                    }
                    iAPButton.onPurchaseFailed.AddListener((p, f) =>
                    {
                        string s;
                        switch (f.reason)
                        {
                            case PurchaseFailureReason.PurchasingUnavailable:
                                s = "Purchase failed...";
                                break;
                            case PurchaseFailureReason.ExistingPurchasePending:
                                s = "An existing purchase is pending\nPlease wait...";
                                break;
                            case PurchaseFailureReason.ProductUnavailable:
                                s = "Product currently unavailable...";
                                break;
                            case PurchaseFailureReason.SignatureInvalid:
                                s = "Product currently unavailable...";
                                break;
                            case PurchaseFailureReason.UserCancelled:
                                s = "Purchase cancelled...";
                                break;
                            case PurchaseFailureReason.PaymentDeclined:
                                s = "Payment declined...";
                                break;
                            case PurchaseFailureReason.DuplicateTransaction:
                                s = "Purchase has already been completed successfully";
                                break;
                            case PurchaseFailureReason.Unknown:
                                s = "Purchase failed...";
                                break;
                            default:
                                s = "Purchase failed...";
                                break;
                        }
                        InfoPopUpManager.Instance.ShowInfo(s);
                    });

                    Product product = CodelessIAPStoreListener.Instance.GetProduct(iAPButton.productId);
                    priceText.text = priceTextPrefix + product.metadata.localizedPriceString;

                    isInitialized = true;
                    isLoading = false;
                    isNoInternet = false;
                }
            }
            else
            {
                if (!isLoading)
                {
                    // Loading...
                    priceText.text = "Loading...";

                    button.onClick.RemoveListener(noInternet);
                    button.onClick.AddListener(loading);

                    isInitialized = false;
                    isLoading = true;
                    isNoInternet = false;
                }
            }
        }
        else
        {
            if (!isNoInternet)
            {
                // No internet connection
                priceText.text = "<sprite=3>";

                button.onClick.RemoveListener(loading);
                if(!isInitialized) button.onClick.AddListener(noInternet);

                isInitialized = false;
                isLoading = false;
                isNoInternet = true;
            }
        }
    }
}
