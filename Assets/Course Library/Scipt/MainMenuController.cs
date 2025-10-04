using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Method to load the Driving Game scene
    public void LoadDrivingGame()
    {
        SceneManager.LoadScene("Prototype 1");
    }

    // Method to load the Flying Game scene
    public void LoadFlyingGame()
    {
        SceneManager.LoadScene("Challenge 1");
    }

    // Method to load the Sumo Game scene
    public void LoadSumoGame()
    {
        SceneManager.LoadScene("Prototype 4");
    }

    // Optional: Method to quit the application
    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
