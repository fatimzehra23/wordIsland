using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToIslands : MonoBehaviour
{
    public void Return()
    {
        Debug.Log("Returning to IslandsScene...");
        SceneManager.LoadScene("IslandsScene");
    }
}
