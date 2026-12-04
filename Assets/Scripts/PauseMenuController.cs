

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu")]
    public GameObject pausePanel;

    [Header("Scene Settings")]
    public string worldScene = "World";
    public string mainMenuScene = "Main Menu";

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("Juego pausado.");
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Debug.Log("Juego reanudado.");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Reiniciar cordura.
        VisibilityController.corduraPersistente = 10;

        SceneManager.LoadScene(
            worldScene,
            LoadSceneMode.Single
        );
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;

        // Reiniciar datos persistentes de la partida.
        VisibilityController.corduraPersistente = 10;

        // Restaurar cursor.
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("Partida terminada. Regresando al menú principal.");

        // Descargar las escenas anteriores.
        SceneManager.LoadScene(
            mainMenuScene,
            LoadSceneMode.Single
        );
    }
}
