using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menuInput : MonoBehaviour
{
    public void ToMain()
    {
        SceneManager.LoadScene("MainScene");
        Debug.Log("enter main scene");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit game");
    }
}
