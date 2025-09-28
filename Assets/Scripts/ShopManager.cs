using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class ShopManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text coinText;

    [Header("Items")]
    public Transform itemImage1;
    public Transform itemImage2;
    public Transform itemImage3;
    public Transform itemImage4;

    private void Start()
    {
        UpdateCoinDisplay();
        Debug.Log("Shop loaded. Current coins: " + CoinManager.Instance.GetCoins());
    }

    // Méthodes publiques pour les boutons UI
    public void Buy1() => BuyItem(20, itemImage1);
    public void Buy2() => BuyItem(25, itemImage2);
    public void Buy3() => BuyItem(30, itemImage3);
    public void Buy4() => BuyItem(40, itemImage4);

    // Méthode principale d'achat
    private void BuyItem(int cost, Transform itemImage)
    {
        int currentCoins = CoinManager.Instance.GetCoins();

        if (currentCoins >= cost)
        {
            CoinManager.Instance.RemoveCoins(cost);
            Debug.Log($"✅ Achat réussi : -{cost} coins");
            UpdateCoinDisplay();
            StartCoroutine(AnimateItem(itemImage));
        }
        else
        {
            Debug.Log($"❌ Pas assez de coins pour acheter l'item à {cost} coins. Coins actuels : {currentCoins}");
        }
    }

    // Animation : agrandit davantage l'image
    private IEnumerator AnimateItem(Transform itemImage)
    {
        Vector3 originalScale = itemImage.localScale;
        Vector3 enlargedScale = originalScale * 3f; // augmenté de 50%
        float duration = 0.5f;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            itemImage.localScale = Vector3.Lerp(originalScale, enlargedScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        itemImage.localScale = enlargedScale;

        elapsed = 0f;
        while (elapsed < duration)
        {
            itemImage.localScale = Vector3.Lerp(enlargedScale, originalScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        itemImage.localScale = originalScale;
    }

    // Met à jour l'affichage des coins
    private void UpdateCoinDisplay()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + CoinManager.Instance.GetCoins();
            Debug.Log("💰 Coin affiché mis à jour : " + coinText.text);
        }
        else
        {
            Debug.LogWarning("coinText n'est pas assigné !");
        }
    }
}
