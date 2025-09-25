using UnityEngine;
using UnityEngine.SceneManagement;

// Simple controls for a manual or help panel within the shop.
public class ShopMenuManual : MonoBehaviour
{
    // The panel to be shown or hidden.
    public GameObject panel;

    // --- Button Methods ---

    public void ShowPanel()
    {
        panel.SetActive(true); // Show the panel.
    }

    public void HidePanel()
    {
        panel.SetActive(false); // Hide the panel.
    }
    
    // Loads the main menu scene.
    public void ChangeScene()
    {
        SceneManager.LoadScene(1);
    }
}