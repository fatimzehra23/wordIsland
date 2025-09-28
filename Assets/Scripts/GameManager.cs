using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [System.Serializable]
    public class WordAnimal
    {
        public string word;
        public AnimalZoom animalZoom; // Script à ajouter à chaque animal
    }

    [Header("🔠 Mots et Animaux")]
    public List<WordAnimal> wordAnimals;

    [Header("💰 Coins")]
    public int coinCount = 0;

    [Header("🛑 UI Game Over")]
    public GameObject gameOverPanel;

    [Header("🎬 Introduction")]
    public GameObject introPanel;           // Panneau d’intro (image + bouton Start)
    public GameObject gameplayElements;     // Tous les objets de gameplay à activer
    public AudioSource introAudio;          // Audio de présentation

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
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); // Cache le panneau Game Over

        if (introPanel != null)
            introPanel.SetActive(true); // Affiche le panneau d’intro

        if (gameplayElements != null)
            gameplayElements.SetActive(false); // Cache les éléments de gameplay

        if (introAudio != null)
            introAudio.Play(); // Joue l'audio d’intro
    }

    // Appelé par le bouton Start
    public void StartGame()
    {
        if (introAudio != null)
            introAudio.Stop();

        if (introPanel != null)
            introPanel.SetActive(false);

        if (gameplayElements != null)
            gameplayElements.SetActive(true);
    }

    // Vérifie la syllabe tapée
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
                Debug.Log("💰 +20 coins ! Total : " + coinCount);

                PlayAnimalZoom(targetWord);
                ResetWord();
            }
        }
        else
        {
            Debug.Log("❌ Mauvaise syllabe ou mauvais ordre !");
            coinCount -= 10;
            Debug.Log("💸 -10 coins ! Total : " + coinCount);
            ResetWord();
        }
    }

    // Fait zoomer l’animal correspondant au mot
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

    // Affiche Game Over quand le joueur tombe
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true); // Affiche le panneau Game Over
    }

    // Relance la scène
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
}
