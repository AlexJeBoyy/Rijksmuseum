using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menuInput : MonoBehaviour
{
    void Update()
    {
        // if spacebar = yes go to mainMenu
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToMainMenu();
        }
    }

    //ToMainScene
    public void ToMainScene()
    {
        SceneManager.LoadScene("MainScene");
        Debug.Log("Main Scene");
    }

    //QuitGame
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit game");
    }

    //ToMainMenu
    public void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Debug.Log("Main Menu");
    }

    //ToAboutUs
    public void ToAboutUs()
    {
        SceneManager.LoadScene("AboutUs");
        Debug.Log("About Us");
    }
}
