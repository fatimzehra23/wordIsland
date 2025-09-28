using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class IslandSceneManager : MonoBehaviour
{
    public TMP_Text coinText;

    public Button consonantIslandButton;
    public GameObject consonantLock;

    public Button blendIslandButton;
    public GameObject blendLock;

    public Button syllableIslandButton;
    public GameObject syllableLock;

    void Start()
    {
        UpdateCoinDisplay();
        UpdateIslandAccess();
    }

    void UpdateCoinDisplay()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + CoinManager.Instance.GetCoins();
        }
    }

    void UpdateIslandAccess()
    {
        // Activer ou désactiver les boutons et verrous selon la progression
        bool vowelDone = ProgressManager.Instance.vowelIslandCompleted;
        bool consonantDone = ProgressManager.Instance.consonantIslandCompleted;
        bool blendDone = ProgressManager.Instance.blendIslandCompleted;

        consonantIslandButton.interactable = vowelDone;
        consonantLock.SetActive(!vowelDone);

        blendIslandButton.interactable = consonantDone;
        blendLock.SetActive(!consonantDone);

        syllableIslandButton.interactable = blendDone;
        syllableLock.SetActive(!blendDone);
    }

    // Navigation vers les scènes
    public void GoToVowelIsland() => SceneManager.LoadScene("VowelIsland");
    public void GoToConsonantIsland() => SceneManager.LoadScene("ConsonantIsland 1");
    public void GoToBlendIsland() => SceneManager.LoadScene("BlendIsland");
    public void GoToSyllabeIsland() => SceneManager.LoadScene("BlendIsland");
    public void GoToTrophyMuseum() => SceneManager.LoadScene("TrophyMuseum");
}
