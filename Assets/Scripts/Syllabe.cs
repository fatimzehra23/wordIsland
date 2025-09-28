using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Syllabe : MonoBehaviour
{
    public string syllabe;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false; // Le son ne joue pas automatiquement
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ContactPoint2D[] contacts = collision.contacts;

            foreach (ContactPoint2D contact in contacts)
            {
                Vector2 normal = contact.normal;

                if (normal.y < -0.5f)
                {
                    Debug.Log("🎵 Syllabe touchée par le haut : " + syllabe);

                    // Joue le son de la syllabe
                    if (audioSource != null && audioSource.clip != null)
                        audioSource.Play();

                    // Vérifie le mot dans le GameManager
                    GameManager1.Instance.CheckSyllabe(syllabe);
                    break;
                }
            }
        }
    }
}
