using UnityEngine;

public class ProgressManager : MonoBehaviour
{
    public static ProgressManager Instance;

    public bool vowelIslandCompleted = false;
    public bool consonantIslandCompleted = false;
    public bool blendIslandCompleted = false;
    public bool syllableIslandCompleted = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Pour garder les données entre scènes
    }

    public int GetTrophyLevel()
    {
        int level = 1;
        if (vowelIslandCompleted) level++;
        if (consonantIslandCompleted) level++;
        if (blendIslandCompleted) level++;
        if (syllableIslandCompleted) level++;
        return Mathf.Clamp(level, 1, 5); // max 5 images de trophée
    }
}
