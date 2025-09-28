using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class InstructionManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text instructionText;
    public TMP_Text coinText;
    public GameObject introPanel;
    public GameObject notificationImage;
    public GameObject gameOverImage;
    public Button introDismissButton;
    public Button returnButton;
    public Button restartButton;

    [Header("Audio")]
    public AudioClip introAudioClip;
    public AudioClip successSound;
    public AudioClip tryAgainSound;
    public AudioClip victorySound;
    public List<AudioClip> instructionAudioClips = new List<AudioClip>();
    private AudioSource audioSource;

    [Header("Instructions")]
    public List<string> instructions = new List<string>();
    private int currentInstructionIndex = 0;

    [Header("Coins")]
    private int coins = 0;

    [Header("Particles")]
    public GameObject successParticlePrefab;

    [Header("Pirate Ship")]
    public Transform pirateShip;
    public float shipScaleStep = 0.1f;
    public float minShipScale = 0.3f;
    public float maxShipScale = 2.0f;

    private bool hasUnlockedIsland = false;
    private bool gameStarted = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Debugging: check if audioSource is assigned
        if (audioSource == null)
        {
            Debug.LogError("AudioSource is not assigned to InstructionManager.");
        }

        // UI setup
        introPanel?.SetActive(true);
        introDismissButton?.gameObject.SetActive(true);
        introDismissButton?.onClick.AddListener(DismissIntro);

        notificationImage?.SetActive(false);
        returnButton?.gameObject.SetActive(false);
        returnButton?.onClick.AddListener(OnInvisibleButtonClick);

        gameOverImage?.SetActive(false);
        restartButton?.gameObject.SetActive(false);
        restartButton?.onClick.AddListener(RestartGame);

        if (introAudioClip != null)
        {
            Debug.Log("Playing intro audio...");
            audioSource.clip = introAudioClip;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("Intro Audio Clip is missing.");
        }

        instructionText.text = "";
        UpdateUI();
    }

    public void DismissIntro()
    {
        introPanel?.SetActive(false);
        gameStarted = true;

        if (instructions.Count > 0)
        {
            instructionText.text = instructions[currentInstructionIndex];
            PlayCurrentInstructionAudio();
        }
    }

    public void CheckInstruction(string triggeredLetter, Vector3 position, Transform letterTransform)
    {
        if (!gameStarted) return;

        if (triggeredLetter == GetCurrentTargetLetter())
        {
            CoinManager.Instance.AddCoins(5);
            currentInstructionIndex++;
            UpdateUI();

            if (successSound != null)
            {
                Debug.Log("Playing success sound...");
                audioSource.PlayOneShot(successSound);
            }
            else
            {
                Debug.LogWarning("Success sound is missing.");
            }

            if (successParticlePrefab != null)
            {
                GameObject particles = Instantiate(successParticlePrefab, position, Quaternion.identity);
                particles.transform.SetParent(letterTransform);
                Destroy(particles, 2f);
            }

            AdjustShipScale(-shipScaleStep);

            if (currentInstructionIndex < instructions.Count)
            {
                instructionText.text = instructions[currentInstructionIndex];
                PlayCurrentInstructionAudio();
            }
            else
            {
                instructionText.text = "Niveau terminé !";
            }
        }
        else
        {
            CoinManager.Instance.RemoveCoins(1);
            UpdateUI();

            if (tryAgainSound != null)
            {
                Debug.Log("Playing try again sound...");
                audioSource.PlayOneShot(tryAgainSound);
            }
            else
            {
                Debug.LogWarning("Try again sound is missing.");
            }

            AdjustShipScale(shipScaleStep);
        }
    }

    public string GetCurrentTargetLetter()
    {
        if (currentInstructionIndex < instructions.Count)
            return instructions[currentInstructionIndex].Substring(instructions[currentInstructionIndex].Length - 1);

        return "";
    }

    private void UpdateUI()
    {
        coinText.text = "Coins: " + CoinManager.Instance.GetCoins();

        if (!hasUnlockedIsland && CoinManager.Instance.GetCoins() >= 30)
        {
            hasUnlockedIsland = true;
            StartCoroutine(ShrinkShipAndShowNotification());
        }
    }

    private void PlayCurrentInstructionAudio()
    {
        if (currentInstructionIndex < instructionAudioClips.Count && instructionAudioClips[currentInstructionIndex] != null)
        {
            Debug.Log("Playing instruction audio...");
            audioSource.Stop();
            audioSource.clip = instructionAudioClips[currentInstructionIndex];
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("Instruction audio clip is missing for index " + currentInstructionIndex);
        }
    }

    private void AdjustShipScale(float scaleChange)
    {
        if (pirateShip == null) return;

        Vector3 newScale = pirateShip.localScale + new Vector3(scaleChange, scaleChange, scaleChange);
        newScale.x = Mathf.Clamp(newScale.x, minShipScale, maxShipScale);
        newScale.y = Mathf.Clamp(newScale.y, minShipScale, maxShipScale);
        newScale.z = Mathf.Clamp(newScale.z, minShipScale, maxShipScale);

        pirateShip.localScale = newScale;

        // Game over if the ship shrinks too much
        if (pirateShip.localScale.x <= -1.3f && gameStarted)
        {
            ShowGameOver();
        }
    }

    private IEnumerator ShrinkShipAndShowNotification()
    {
        if (pirateShip != null)
        {
            float duration = 2f;
            float elapsed = 0f;
            Vector3 startScale = pirateShip.localScale;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                pirateShip.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                elapsed += Time.deltaTime;
                yield return null;
            }

            pirateShip.localScale = Vector3.zero;
        }

        notificationImage?.SetActive(true);
        returnButton?.gameObject.SetActive(true);
    }

    private void ShowGameOver()
    {
        gameOverImage?.SetActive(true);
        restartButton?.gameObject.SetActive(true);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnInvisibleButtonClick()
    {
        ProgressManager.Instance.vowelIslandCompleted = true;
        SceneManager.LoadScene("IslandsScene");
    }
}
