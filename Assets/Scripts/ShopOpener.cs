using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopOpener : MonoBehaviour
{
    public void OpenShop()
    {
        Debug.Log("Shop button clicked. Loading ShopScene...");
        SceneManager.LoadScene("ShopScene");
    }
}
