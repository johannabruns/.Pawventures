using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Manages main menu navigation, scene loading, and quitting the game.
public class MainMenu : MonoBehaviour
{
    // Animator for scene transitions.
    public Animator exitAnimator;
    // Disclaimer panel shown on first launch.
    public GameObject disclaimer;

    // --- Scene Loading Methods for UI Buttons ---
    public void BackToMenu() => SceneManager.LoadScene(1);
    public void LoadShopScene() => SceneManager.LoadScene(2);
    public void LoadInterviewSequence() => SceneManager.LoadScene(3);
    public void StartLevelOne() => SceneManager.LoadScene(4);
    public void StartLevelTwo() => SceneManager.LoadScene(7);
    public void StartLevelThree() => SceneManager.LoadScene(10);
    public void LoadSceneByIndex(int index) => SceneManager.LoadScene(index);

    // Loads a scene after a delay, allowing for an exit animation.
    public void LoadSceneWithDelay(int sceneIndex)
    {
        StartCoroutine(WaitThenLoadScene(1f, sceneIndex));
        exitAnimator.SetTrigger("SceneExit");
    }

    private IEnumerator WaitThenLoadScene(float seconds, int sceneIndex)
    {
        yield return new WaitForSeconds(seconds);
        SceneManager.LoadScene(sceneIndex);
    }
    
    // --- Static Helper Methods ---

    // Converts a scene build index to a logical level number (0, 1, 2).
    public static int GetLevel()
    {
        int lvl = SceneManager.GetActiveScene().buildIndex;
        if (lvl >= 4 && lvl <= 6) return 0;
        if (lvl >= 7 && lvl <= 9) return 1;
        if (lvl >= 10 && lvl <= 12) return 2;
        throw new System.Exception($"Current scene ({lvl}) is not part of a level.");
    }

    // Gets the build index of the first scene for a given level.
    public static int GetFirstChapter(int level)
    {
        switch (level)
        {
            case 0: return 4;
            case 1: return 7;
            case 2: return 10;
            default: throw new System.Exception($"Level ({level}) is not a valid level.");
        }
    }

    // --- Initialization & Disclaimer ---

    private void Start()
    {
        // Show disclaimer on first launch if it hasn't been read.
        if (disclaimer != null && !GameData.Instance.readDisclaimer)
        {
            disclaimer.SetActive(true);
        }
    }
    
    public void ReadDisclaimer()
    {
        GameData.Instance.readDisclaimer = true;
    }

    // Quits the application (handles Editor vs. Build).
    public void Exit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}