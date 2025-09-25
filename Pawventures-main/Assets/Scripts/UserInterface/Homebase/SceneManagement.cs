using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Handles basic scene switching.
public class SceneManagement : MonoBehaviour
{
     // Loads the Main Menu scene (typically build index 1).
    public void ChangeToMainMenu()
        {
        SceneManager.LoadScene(1);
        }
}
