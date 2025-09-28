using UnityEngine;

public class FloatingCloud : MonoBehaviour
{
    public float amplitude = 0.5f;     // Hauteur du mouvement
    public float frequency = 1f;       // Vitesse du mouvement
    public bool horizontal = false;    // Mouvement horizontal ou vertical

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * frequency) * amplitude;
        if (horizontal)
            transform.localPosition = startPos + new Vector3(offset, 0f, 0f);
        else
            transform.localPosition = startPos + new Vector3(0f, offset, 0f);
    }
}
