using System.Collections;
using UnityEngine;

public class MouvementMonstre : MonoBehaviour
{
    public float amplitude = 0.5f;  // Mouvement gauche-droite
    public float vitesse = 1.0f;    // Vitesse du mouvement
    public float vitesseRotation = 18.0f; // Vitesse de rotation (plus petit = plus lent)

    private Vector3 positionInitiale;

    void Start()
    {
        positionInitiale = transform.position;
    }

    void Update()
    {
        // Mouvement gauche/droite
        float nouvellePositionX = positionInitiale.x + Mathf.Sin(Time.time * vitesse) * amplitude;
        transform.position = new Vector3(nouvellePositionX, transform.position.y, transform.position.z);

        // Rotation lente autour de Y
        transform.Rotate(0, Mathf.Sin(Time.time * vitesse) * vitesseRotation * Time.deltaTime, 0);
    }
}
