using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menuInput : MonoBehaviour
{
    public void ToMainScene()
    {
        SceneManager.LoadScene("MainScene");
        Debug.Log("enter main scene");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit game");
    }
    public void ToMainMenu()
    {
        SceneManager.LoadScene("DeanPauseScene");
        Debug.Log("Quit game");
    }
}
