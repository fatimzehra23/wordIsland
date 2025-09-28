using UnityEngine;

public class PirateShipFloating : MonoBehaviour
{
    public float floatAmplitude = 0.2f; // hauteur du mouvement
    public float floatFrequency = 1f;   // vitesse du mouvement

    public float tiltAmplitude = 2f;    // amplitude du balancement (rotation)
    public float tiltFrequency = 1.5f;  // vitesse du balancement

    public float driftSpeed = 0.1f;     // vitesse du déplacement horizontal (vers la droite)

    private Vector3 startPos;
    private float timer;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Mouvement vertical de va-et-vient
        float floatY = Mathf.Sin(timer * floatFrequency) * floatAmplitude;

        // Rotation gauche-droite pour le balancement
        float tiltZ = Mathf.Sin(timer * tiltFrequency) * tiltAmplitude;

        // Mouvement lent vers la droite
        float driftX = timer * driftSpeed;

        // Appliquer le mouvement combiné
        transform.position = new Vector3(startPos.x + driftX, startPos.y + floatY, startPos.z);
        transform.rotation = Quaternion.Euler(0f, 0f, tiltZ);
    }
}
