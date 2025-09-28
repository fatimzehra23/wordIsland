using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class MotBlend
{
    public string mot;
    public string blend;
    public GameObject monstre;
}

public class BlendBattleManager : MonoBehaviour
{
    [Header("UI Références")]
    public TMP_Text motText;
    public TMP_Text scoreText;
    public GameObject messageFin;
    public GameObject boutonRetour;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip audioIntro;
    public AudioClip successSound;
    public AudioClip failSound;

    [Header("Effets & Monstres")]
    public GameObject effetMagique;
    public List<MotBlend> listeMots = new List<MotBlend>();

    [Header("Écran d’introduction")]
    public GameObject ecranIntro;

    private int index = 0;
    private int score = 0;
    private bool jeuTermine = false;
    private bool jeuCommence = false;
    private string correctBlend;

    void Start()
    {
        if (listeMots.Count == 0)
        {
            Debug.LogError("❌ La liste des mots est vide !");
            return;
        }

        // Récupère le score depuis le CoinManager
        score = CoinManager.Instance.GetCoins();
        scoreText.text = "Coins : " + score;
        boutonRetour.SetActive(false);
        ecranIntro.SetActive(true);

        if (audioIntro != null && audioSource != null)
        {
            audioSource.PlayOneShot(audioIntro);
        }
    }
 
    public void CommencerJeu()
    {
        if (jeuCommence) return;

        jeuCommence = true;
        ecranIntro.SetActive(false);
        ChargerProchainMot();
    }

    public void CheckBlend(string selectedBlend)
    {
        if (jeuTermine || !jeuCommence) return;

        if (selectedBlend == correctBlend)
        {
            CoinManager.Instance.AddCoins(15);
            score = CoinManager.Instance.GetCoins();
            scoreText.text = "Coins : " + score;

            if (successSound != null && audioSource != null)
                audioSource.PlayOneShot(successSound);

            GameObject monstreActuel = listeMots[index].monstre;
            if (monstreActuel != null)
            {
                if (effetMagique != null)
                    Instantiate(effetMagique, monstreActuel.transform.position, Quaternion.identity);

                Destroy(monstreActuel);
            }

            Debug.Log("✅ Bonne réponse !");
            index++;
            Invoke(nameof(ChargerProchainMot), 1.5f);
        }
        else
        {
            CoinManager.Instance.RemoveCoins(5);
            score = CoinManager.Instance.GetCoins();
            scoreText.text = "Coins : " + score;

            if (failSound != null && audioSource != null)
                audioSource.PlayOneShot(failSound);

            Debug.Log("❌ Mauvaise réponse !");
        }
    }

    public void ChargerProchainMot()
    {
        if (index < listeMots.Count)
        {
            MotBlend courant = listeMots[index];
            motText.text = "What is the blend in: " + courant.mot;
            correctBlend = courant.blend;
        }
        else
        {
            FinDuJeu();
        }
    }

    public void FinDuJeu()
    {
        jeuTermine = true;
        messageFin.SetActive(true);
        motText.text = "🎉 Jeu terminé ! Score final : " + score;
        boutonRetour.SetActive(true);
        Debug.Log("🎉 Le jeu est terminé !");
    }

    public void ChargerIslandsScene()
    {
        ProgressManager.Instance.blendIslandCompleted = true;
        SceneManager.LoadScene("IslandsScene");
    }
}
