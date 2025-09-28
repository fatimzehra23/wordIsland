using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager1 : MonoBehaviour
{
    public static GameManager1 Instance;

    [System.Serializable]
    public class WordAnimal
    {
        public string word;
        public AnimalZoom animalZoom;
    }

    [Header("🔠 Mots et Animaux")]
    public List<WordAnimal> wordAnimals;

    [Header("💰 Coins")]
    public int coinCount = 0;
    public TextMeshProUGUI coinText;

    [Header("🛑 UI Game Over")]
    public GameObject gameOverPanel;

    [Header("🏁 UI Fin de Jeu")]
    public GameObject endGamePanel;

    [Header("🎬 Introduction")]
    public GameObject introPanel;
    public AudioSource introAudio;

    private Dictionary<string, string[]> wordSyllables = new Dictionary<string, string[]>
    {
        { "panther", new string[] { "pan", "th", "er" } },
        { "tiger",   new string[] { "ti", "ger" } },
        { "river",   new string[] { "riv", "er" } },
        { "monkey",  new string[] { "mon", "key" } },
        { "donkey",  new string[] { "don", "key" } }
    };

    private List<string> syllables = new List<string>();
    private string[] correctOrder = null;
    private string targetWord = "";
    private int currentIndex = 0;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        gameOverPanel?.SetActive(false);
        endGamePanel?.SetActive(false);
        introPanel?.SetActive(true);
        introAudio?.Play();
        UpdateCoinText();
    }

    public void StartGame()
    {
        introAudio?.Stop();
        introPanel?.SetActive(false);
    }

    public void CheckSyllabe(string syllabe)
    {
        if (correctOrder == null)
        {
            foreach (var pair in wordSyllables)
            {
                if (pair.Value[0] == syllabe)
                {
                    targetWord = pair.Key;
                    correctOrder = pair.Value;
                    currentIndex = 1;
                    syllables.Clear();
                    syllables.Add(syllabe);
                    Debug.Log("🎯 Nouveau mot choisi : " + targetWord);
                    return;
                }
            }

            Debug.Log("❌ Mauvais début");
            coinCount -= 10;
            UpdateCoinText();
            Debug.Log("💸 -10 coins ! Total : " + coinCount);
            return;
        }

        if (currentIndex < correctOrder.Length && syllabe == correctOrder[currentIndex])
        {
            syllables.Add(syllabe);
            currentIndex++;

            string formed = string.Join("", syllables);
            Debug.Log("Formé : " + formed);

            if (formed == targetWord)
            {
                Debug.Log("✅ Mot correct : " + targetWord);
                coinCount += 20;
                UpdateCoinText();
                Debug.Log("💰 +20 coins ! Total : " + coinCount);

                PlayAnimalZoom(targetWord);
                ResetWord();

                if (coinCount >= 70)
                {
                    ShowEndGame();
                }
            }
        }
        else
        {
            Debug.Log("❌ Mauvaise syllabe ou mauvais ordre !");
            coinCount -= 10;
            UpdateCoinText();
            Debug.Log("💸 -10 coins ! Total : " + coinCount);
            ResetWord();
        }
    }

    private void PlayAnimalZoom(string word)
    {
        foreach (var wa in wordAnimals)
        {
            if (wa.word.ToLower() == word.ToLower() && wa.animalZoom != null)
            {
                wa.animalZoom.PlayZoom();
                break;
            }
        }
    }

    public void ShowGameOver()
    {
        gameOverPanel?.SetActive(true);
    }

    public void ShowEndGame()
    {
        endGamePanel?.SetActive(true);
        ProgressManager.Instance.vowelIslandCompleted = true;
        StartCoroutine(GoToIslandSceneAfterDelay(10f));
    }

    private IEnumerator GoToIslandSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("IslandsScene");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ResetWord()
    {
        targetWord = "";
        correctOrder = null;
        currentIndex = 0;
        syllables.Clear();
    }

    private void UpdateCoinText()
    {
        if (coinText != null)
            coinText.text = "Coins : " + coinCount;
    }
}
