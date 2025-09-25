using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// A simple debug tool to quickly skip to the main menu.
public class SkipScene : MonoBehaviour
{
    void Update()
    {
        // Press 'A' to load the main menu (scene index 1).
        if(Input.GetKeyDown(KeyCode.A))
        {
            SceneManager.LoadScene(1);
        }
    }
}