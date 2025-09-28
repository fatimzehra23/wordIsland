using UnityEngine;

public class VowelClick : MonoBehaviour
{
    public AudioClip vowelSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = vowelSound;
    }

    void OnMouseDown()
    {
        if (vowelSound != null)
        {
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("Aucun son assigné à " + gameObject.name);
        }
    }
}
