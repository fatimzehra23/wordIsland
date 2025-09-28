using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton : MonoBehaviour
{
    public string sceneToLoad = "IslandsScene"; // Mets ici le nom exact de ta scène principale

    public void GoBack()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
