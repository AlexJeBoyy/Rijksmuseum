using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menuInput : MonoBehaviour
{

    public GameObject toScene;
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
    }

    //QuitGame
    public void QuitGame()
    {
        Application.Quit();
    }

    //ToMainMenu
    public void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    //ToAboutUs
    public void ToAboutUs()
    {
        SceneManager.LoadScene("AboutUs");
    }

    public void stupidFix()
    {
        SceneManager.LoadScene("DeanPauseMenu");
    }
}
