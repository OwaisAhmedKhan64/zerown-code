using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private int maxLives = 1;
    private int currentLives;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            currentLives = maxLives;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoseLife()
    {
        currentLives--;
        Debug.Log("Live Remaining: " + currentLives);

        if (currentLives == 0)
        {
            ShowGameOverScreen();
        }
        else
        {
            RestartLevel();
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
        currentLives = maxLives;
    }

    public void ResetGame()
    {
        currentLives = maxLives;
        Time.timeScale = 1;
        SceneManager.LoadScene(1);
    }

    private void ShowGameOverScreen()
    {
        GameObject gameOverPanel = GameObject.Find("Canvas").transform.Find("GameOverPanel").gameObject;

        if (gameOverPanel == null) return;

        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public static void StaticReset() 
    { 
        instance.ResetGame(); 
    }
    public static void StaticMenu()
    {
        instance.GoToMainMenu();
    }
}
