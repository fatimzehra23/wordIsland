using UnityEngine;

public class Revealable : MonoBehaviour
{
    public AudioClip revealSound;
    public ParticleSystem revealEffect;
    private bool isRevealed = false;

    public void Reveal()
    {
        if (isRevealed) return;

        GetComponent<SpriteRenderer>().color = Color.white; // make visible
        if (revealSound) AudioSource.PlayClipAtPoint(revealSound, transform.position);
        if (revealEffect) Instantiate(revealEffect, transform.position, Quaternion.identity);

        isRevealed = true;
    }
}
