using UnityEngine;
using UnityEngine.UI;

public class TrophyMuseumManager : MonoBehaviour
{
    public Image trophyImage;             // à assigner dans l'inspecteur
    public Sprite[] trophyStages;         // images du trophée (de 1 à 5 étapes)

    void Start()
    {
        int level = ProgressManager.Instance.GetTrophyLevel();
        trophyImage.sprite = trophyStages[level - 1];
    }
}
