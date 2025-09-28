using UnityEngine;

public class AnimalZoom : MonoBehaviour
{
    private Vector3 originalScale;
    public float zoomScale = 1.4f;
    public float zoomDuration = 0.5f;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    public void PlayZoom()
    {
        StopAllCoroutines(); // au cas où
        StartCoroutine(ZoomCoroutine());
    }

    private System.Collections.IEnumerator ZoomCoroutine()
    {
        // Zoom avant
        float t = 0;
        while (t < zoomDuration)
        {
            transform.localScale = Vector3.Lerp(originalScale, originalScale * zoomScale, t / zoomDuration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.localScale = originalScale * zoomScale;

        // Pause rapide
        yield return new WaitForSeconds(0.3f);

        // Retour à la taille normale
        t = 0;
        while (t < zoomDuration)
        {
            transform.localScale = Vector3.Lerp(originalScale * zoomScale, originalScale, t / zoomDuration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.localScale = originalScale;
    }
}
