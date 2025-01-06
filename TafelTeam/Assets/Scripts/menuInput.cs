using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menuInput : MonoBehaviour
{
    public void ToMainScene()
    {
        SceneManager.LoadScene("MainScene");
        Debug.Log("Main Scene");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit game");
    }
    public void ToMainMenu()
    {
        SceneManager.LoadScene("DeanPauseScene");
        Debug.Log("Main Menu");
    }

    public void ToAboutPage()
    {
        SceneManager.LoadScene("DeanAboutUs");
        Debug.Log("About Page");
    }
}
