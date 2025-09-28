using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AnimalSoundTrigger : MonoBehaviour
{
    public AudioClip animalSound;           // Le son de l’animal
    public float triggerDistance = 3f;      // Distance de déclenchement
    private Transform player;
    private AudioSource audioSource;
    private bool hasPlayed = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = animalSound;
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (!hasPlayed && Vector2.Distance(player.position, transform.position) < triggerDistance)
        {
            audioSource.Play();
            hasPlayed = true; // pour éviter que ça joue plusieurs fois
        }

    }
}
