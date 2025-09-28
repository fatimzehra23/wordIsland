using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class WordPuzzle : MonoBehaviour
{
    [Header("Mots et indices")]
    public string[] correctWords = { "CAT", "BAT", "RAT" };
    public Sprite[] wordImages;
    public AudioClip[] wordAudios;

    [Header("UI")]
    public TMP_Text coinsText;
    public Image hintImage;
    public GameObject correctMarker;
    public GameObject falseMarker;
    public GameObject endGameButton;
    public GameObject princessImage;
    public GameObject introPanel;

    [Header("Slots et Audio")]
    public SlotDrop[] slots;
    public AudioSource audioSource;
    public AudioClip yahooSound;
    public AudioClip introSound;
    public AudioClip tryAgainSound;

    [HideInInspector] public string playerWord = "_";
    private int coins = 0;
    private int currentWordIndex = 0;

    void Start()
    {
        InitializeUI();
        UpdateCoinsText();
        PlayIntroSound();
    }

    private void InitializeUI()
    {
        endGameButton?.SetActive(false);
        princessImage?.SetActive(false);
        introPanel?.SetActive(true);
    }

    private void PlayIntroSound()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (introSound != null)
            audioSource.PlayOneShot(introSound);
    }

    public void OnIntroClicked()
    {
        introPanel?.SetActive(false);
        StartGame();
    }

    private void StartGame()
    {
        ShowHintForCurrentWord();
    }

    public void CheckWord()
    {
        ResetMarkers();

        if (!AreAllSlotsFilled())
            return;

        char[] letters = new char[slots.Length];

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].transform.childCount > 0)
            {
                Draggable letter = slots[i].transform.GetChild(0).GetComponent<Draggable>();
                letters[i] = letter.letter[0];
            }
        }

        playerWord = new string(letters).Replace("_", "").ToUpper().Trim();
        Debug.Log("Mot entré : " + playerWord);

        if (currentWordIndex < correctWords.Length &&
            playerWord == correctWords[currentWordIndex].ToUpper().Trim())
        {
            OnCorrectWord();
        }
        else
        {
            OnIncorrectWord();
        }
    }

    private bool AreAllSlotsFilled()
    {
        foreach (SlotDrop slot in slots)
        {
            if (slot.transform.childCount == 0)
            {
                Debug.Log("Tous les slots ne sont pas remplis.");
                return false;
            }
        }
        return true;
    }

    private void OnCorrectWord()
    {
        correctMarker?.SetActive(true);
        CoinManager.Instance.AddCoins(10);
        UpdateCoinsText();
        ResetSlotPositions();
        currentWordIndex++;

        if (currentWordIndex < correctWords.Length)
        {
            StartCoroutine(PlayYahooThenShowNextHint());
        }
        else
        {
            Debug.Log("🎉 Tous les mots ont été trouvés !");
            hintImage.enabled = false;
            StartCoroutine(ShowPrincessThenEndGame());
        }
    }

    private void OnIncorrectWord()
    {
        falseMarker?.SetActive(true);

        // Jouer le son d'erreur
        if (audioSource != null && tryAgainSound != null)
            audioSource.PlayOneShot(tryAgainSound);

        // Retirer 5 coins sans aller en dessous de 0
        CoinManager.Instance.RemoveCoins(5);
        UpdateCoinsText();

        StartCoroutine(ResetAfterWrongWord());
    }

    private void UpdateCoinsText()
    {
        coins = CoinManager.Instance.GetCoins();
        if (coinsText != null)
            coinsText.text = "Coins: " + coins;
    }

    private void ResetSlotPositions()
    {
        foreach (SlotDrop slot in slots)
        {
            if (slot.transform.childCount > 0)
            {
                Draggable letter = slot.transform.GetChild(0).GetComponent<Draggable>();
                letter?.ResetPosition();
            }
        }
    }

    private IEnumerator PlayYahooThenShowNextHint()
    {
        if (audioSource != null && yahooSound != null)
            audioSource.PlayOneShot(yahooSound);

        yield return new WaitForSeconds(1f);
        ShowHintForCurrentWord();
    }

    private void ShowHintForCurrentWord()
    {
        if (hintImage != null && currentWordIndex < wordImages.Length)
        {
            hintImage.sprite = wordImages[currentWordIndex];
            hintImage.enabled = true;

            if (audioSource != null &&
                currentWordIndex < wordAudios.Length &&
                wordAudios[currentWordIndex] != null)
            {
                audioSource.PlayOneShot(wordAudios[currentWordIndex]);
            }
        }
    }

    private IEnumerator ShowPrincessThenEndGame()
    {
        if (princessImage != null)
        {
            princessImage.SetActive(true);
            yield return new WaitForSeconds(3f);
            princessImage.SetActive(false);
        }

        if (endGameButton != null)
        {
            endGameButton.SetActive(true);
            Debug.Log("✅ Le bouton de fin est activé !");
        }
    }

    public void ResetMarkers()
    {
        correctMarker?.SetActive(false);
        falseMarker?.SetActive(false);
    }

    private IEnumerator ResetAfterWrongWord()
    {
        yield return new WaitForSeconds(2f);

        foreach (SlotDrop slot in slots)
        {
            if (slot.transform.childCount > 0)
            {
                Draggable letter = slot.transform.GetChild(0).GetComponent<Draggable>();
                letter?.ResetPosition();
            }
        }

        playerWord = "_";
        ResetMarkers();
        Debug.Log("Réinitialisation du mot : " + playerWord);
    }

    public void ReturnToIslandScene()
    {
        ProgressManager.Instance.consonantIslandCompleted = true;
        SceneManager.LoadScene("IslandsScene");
    }
}
