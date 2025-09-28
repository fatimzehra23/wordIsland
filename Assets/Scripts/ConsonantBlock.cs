using UnityEngine;

public class ConsonantBlock : MonoBehaviour
{
    public AudioClip consonantSound;
    private AudioSource audioSource;

    void Start() {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = consonantSound;
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            audioSource.Play();
            // Ajoute une animation ici si tu veux
        }
    }
}
