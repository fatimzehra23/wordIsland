using UnityEngine;

public class BirdArcMovement : MonoBehaviour
{
    public float horizontalSpeed = 2f;    // Vitesse horizontale
    public float verticalAmplitude = 0.5f; // Hauteur de l'onde
    public float verticalFrequency = 1f;   // Fréquence de l’onde
    public float directionTime = 4f;       // Temps avant d’inverser la direction

    private float direction = 1f;          // Direction horizontale (1 ou -1)
    private float timer;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        timer = directionTime;
    }

    void Update()
    {
        // Avancer horizontalement
        transform.Translate(Vector3.right * direction * horizontalSpeed * Time.deltaTime);

        // Mouvement vertical en vague sinusoïdale
        float newY = startPosition.y + Mathf.Sin(Time.time * verticalFrequency) * verticalAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // Inverser la direction après un temps
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            direction *= -1f;
            Flip();
            timer = directionTime;
        }
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }
}
