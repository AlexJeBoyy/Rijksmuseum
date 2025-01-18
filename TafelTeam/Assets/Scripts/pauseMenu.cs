using UnityEngine;

public class pauseMenu : MonoBehaviour
{
    public GameObject PausePanel;

    void Update()
    {
        // if spacebar = yes go to mainMenu
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Pause();
        }
    }

    // set pause panal inactive
    public void Pause() {
        PausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    // set pause panal inactive
    public void Continue() {
        PausePanel.SetActive(false);
        Time.timeScale = 1;
}
}
