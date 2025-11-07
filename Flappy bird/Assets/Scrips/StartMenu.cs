using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartMenu : MonoBehaviour
{
    public GameObject startPanel;  // el panel con el botón Play
    public GameObject gameObjects; // todo lo del juego (pájaro, tubos, piso, etc.)

    void Start()
    {
        // Al inicio, solo mostramos el menú
        if (startPanel != null)
            startPanel.SetActive(true);

        if (gameObjects != null)
            gameObjects.SetActive(false);

        Time.timeScale = 0f; // pausa el juego hasta que le den play
    }

    public void PlayGame()
    {
        if (startPanel != null)
            startPanel.SetActive(false);

        if (gameObjects != null)
            gameObjects.SetActive(true);

        Time.timeScale = 1f; // reanuda el juego
    }
}