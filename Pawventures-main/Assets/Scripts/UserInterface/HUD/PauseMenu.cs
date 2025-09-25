using UnityEngine;
using UnityEngine.SceneManagement;

// Manages the pause menu functionality, including game state and UI.
public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public GameObject controlsUI;
    public GameObject settingsPanel;
    public AudioSource clickSound;

    // Singleton instance for easy access.
    public static PauseMenu Instance { get; private set; }
    
    // Is the game currently paused?
    public bool IsPaused { get; private set; }

    private void Awake()
    {
        // Standard Singleton pattern to ensure only one instance exists.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // Keep the pause menu persistent across scenes.
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        // Toggle pause menu with 'P' or 'Escape' key.
        if ((Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape)) && pauseMenuUI != null)
        {
            if (!IsPaused)
            {
                OpenPauseMenu();
            }
            else
            {
                ClosePauseMenu();
            }
        }
    }

    public void OpenPauseMenu()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
            clickSound.Play();
            IsPaused = true;
            Time.timeScale = 0; // Freeze the game.
        }
    }

    public void ClosePauseMenu()
    {
        if (pauseMenuUI != null)
        {
            settingsPanel.SetActive(false);
            controlsUI.SetActive(false);
            pauseMenuUI.SetActive(false);
            IsPaused = false;
            Time.timeScale = 1; // Unfreeze the game.
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1; // Ensure time is unfrozen before leaving the scene.
        ClosePauseMenu();
        SceneManager.LoadScene(1);
    }
    
    public void OpenInstagram()
    {
        Application.OpenURL("https://www.instagram.com/play.pawventures?utm_source=ig_web_button_share_sheet&igsh=ZDNlZDc0MzIxNw==");
    }

    public void OpenTikTok()
    {
        Application.OpenURL("https://www.tiktok.com/@tierschutzverein_limes?is_from_webapp=1&sender_device=pc");
    }

    public void Exit()
    {
        #if UNITY_EDITOR
        // In the Unity Editor.
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        // In a built game.
        Application.Quit();
        #endif
    }
}