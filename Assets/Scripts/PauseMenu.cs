using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{

public GameObject pauseMenuUI;

    // In Tetris.unity sitzen zwei PauseMenu-Komponenten (eine auf dem Pausen-Panel selbst).
    // Der Zustand ist deshalb gemeinsam (static), und pro Frame wird nur einmal umgeschaltet,
    // sonst heben sich die beiden bei Esc gegenseitig auf.
    static bool isGamePaused = false;
    static int lastToggleFrame = -1;

    void Awake()
    {
        // Neue Szene/Runde: nie pausiert starten.
        isGamePaused = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && lastToggleFrame != Time.frameCount)
        {
            lastToggleFrame = Time.frameCount;
            if (isGamePaused)
            {
                ResumeGame();
            }

            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isGamePaused = true;

    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isGamePaused = false;
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        isGamePaused = false;
        Destroy(Camera.main.gameObject);
        SceneManager.LoadScene(0);
    }
}
