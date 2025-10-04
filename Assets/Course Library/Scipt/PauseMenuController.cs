using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    public GameObject pauseMenuCanvas;
    private bool isPaused = false;

    // Awake is called before Start - ensures canvas is hidden immediately
    void Awake()
    {
        // Make sure the pause menu is hidden at the very beginning
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }
        isPaused = false;
        Time.timeScale = 1f; // Ensure game is running normally
    }

    // Start is called before the first frame update
    void Start()
    {
        // Double-check that the pause menu is hidden at start
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Check if ESC key is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Method to pause the game
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freeze the game
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(true);
        }
    }

    // Method to resume the game (for Continue button)
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Unfreeze the game
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }
    }

    // Method to exit to main menu (for Exit to Menu button)
    public void ExitToMenu()
    {
        Time.timeScale = 1f; // Make sure time scale is reset
        SceneManager.LoadScene("MainMenu");
    }

    // Method to restart the current scene (for Restart button)
    public void RestartGame()
    {
        Time.timeScale = 1f; // Make sure time scale is reset
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
