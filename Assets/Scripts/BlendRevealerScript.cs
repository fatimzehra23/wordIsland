using UnityEngine;

public class BlendRevealerScript : MonoBehaviour
{
    public float revealDistance = 5f;
    public LayerMask revealableLayer;

    void Update()
    {
        RevealBlends();
    }

    public void RevealBlends()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, revealDistance, revealableLayer);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.GetComponent<Revealable>())
            {
                hitCollider.GetComponent<Revealable>().Reveal();
            }
        }
    }
}
