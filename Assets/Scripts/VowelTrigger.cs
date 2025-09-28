using UnityEngine;
using System.Collections;

public class VowelTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip vowelSound;       // Le son de la voyelle
    [SerializeField] private AudioClip tryAgainSound;    // Le son "try again"
    [SerializeField] private string vowelLetter;         // Exemple: "A", "E", "I", "O", "U"

    private AudioSource audioSource;
    private InstructionManager instructionManager;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("No AudioSource found on " + gameObject.name);
            return;
        }

        if (vowelSound == null)
        {
            Debug.LogError("No vowelSound assigned to " + gameObject.name);
            return;
        }

        instructionManager = FindFirstObjectByType<InstructionManager>();
        if (instructionManager == null)
        {
            Debug.LogError("No InstructionManager found in scene");
            return;
        }

        Debug.Log("VowelTrigger initialized on " + gameObject.name + " with letter: " + vowelLetter);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger entered by: " + other.gameObject.name + " with tag: " + other.tag);

        if (other.CompareTag("Player"))
        {
            string targetLetter = instructionManager.GetCurrentTargetLetter();

            if (vowelLetter == targetLetter)
            {
                Debug.Log("Correct letter! Completing instruction.");
                StartCoroutine(PlayVowelAndComplete());
            }
            else
            {
                Debug.Log("Incorrect letter. Expected: " + targetLetter + ", got: " + vowelLetter);

                if (tryAgainSound != null)
                {
                    AudioSource.PlayClipAtPoint(tryAgainSound, transform.position, 5f);
                }

                // ✅ Appel corrigé avec les 3 arguments attendus
                instructionManager.CheckInstruction(vowelLetter, transform.position, transform);
            }
        }
    }

    private IEnumerator PlayVowelAndComplete()
    {
        // Joue le son de la bonne voyelle
        audioSource.clip = vowelSound;
        audioSource.Play();

        // Attends 1 seconde avant de compléter l’instruction
        yield return new WaitForSeconds(1f);

        // ✅ Appel mis à jour avec position et transform pour afficher des effets
        instructionManager.CheckInstruction(vowelLetter, transform.position, transform);
    }
}
