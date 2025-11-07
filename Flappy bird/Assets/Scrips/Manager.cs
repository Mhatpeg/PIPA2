using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Manager : MonoBehaviour
{
    public static Manager instance;
    public GameObject gameCanvas;
    private bool isGameOver = false;
    public TMP_Text finalScoreText; //  puntaje final
    public TMP_Text highScoreText;  //  Mejor puntaje guardado
    public TMP_Text scoreText;
    private int score = 0;

    void Awake()
    {
        
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (gameCanvas != null)
            gameCanvas.SetActive(false);  
    }

    void Update()
    {

    }

    // función para sumar puntos
    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreUI();
    }
    // Actualiza el texto

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        // Mostrar panel de Game Over
        if (gameCanvas != null)
        {
            gameCanvas.SetActive(true);
        }

        // Mostrar puntaje final
        if (finalScoreText != null)
            finalScoreText.text = "Puntaje: " + score.ToString();

        // Guardar y mostrar High Score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        if (highScoreText != null)
            highScoreText.text = "Mejor: " + highScore.ToString();

        Time.timeScale = 0f; // Pausa el juego
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
