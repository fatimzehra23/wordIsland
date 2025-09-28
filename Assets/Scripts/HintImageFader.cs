using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HintImageFader : MonoBehaviour
{
    private Image image;
    public float fadeDuration = 1f;

    void Awake()
    {
        image = GetComponent<Image>();
        if (image != null)
        {
            Color c = image.color;
            c.a = 0f; // Transparent au départ
            image.color = c;
        }
    }

    public void ShowImageWithFade(Sprite newSprite)
    {
        if (image != null)
        {
            image.sprite = newSprite;
            StopAllCoroutines();
            StartCoroutine(FadeIn());
        }
    }

    private IEnumerator FadeIn()
    {
        float timer = 0f;
        Color c = image.color;
        c.a = 0f;
        image.color = c;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            image.color = c;
            yield return null;
        }

        c.a = 1f;
        image.color = c;
    }
}
