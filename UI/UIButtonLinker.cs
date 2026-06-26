using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIButtonLinker : MonoBehaviour
{
    public void RestartGame()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.ResetGame();
        }
    }

    public void ReturnToMenu()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GoToMainMenu();
        }
    }

    public void NextMission()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
