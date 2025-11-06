using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{

    public GameObject gameCanvas;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {

    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (gameCanvas != null)
        {
            gameCanvas.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
