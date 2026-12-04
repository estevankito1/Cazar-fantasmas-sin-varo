
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class MiniGameManager : MonoBehaviour
{
    [Header("Player Settings")]
    public int lives = 3;

    [Header("Victory Settings")]
    public int kills = 0;
    public int killsToWin = 10;

    [Header("UI - Objective")]
    public TMP_Text objectiveText;
    public TMP_Text killsText;

    [Header("UI - Lives")]
    public Image[] heartImages;

    [Header("UI - Result")]
    public TMP_Text resultText;

    [Header("Scene Settings")]
    public float returnDelay = 2f;

    public bool gameOver = false;

    void Start()
    {
        // Asegurar que el juego comience sin pausas.
        Time.timeScale = 1f;

        if (resultText != null)
        {
            resultText.gameObject.SetActive(false);
        }

        UpdateUI();
    }

    public void TakeDamage()
    {
        if (gameOver) return;

        lives--;
        lives = Mathf.Max(0, lives);

        Debug.Log("Vidas restantes: " + lives);

        UpdateUI();

        if (lives <= 0)
        {
            // Perder 4 puntos de cordura.
            VisibilityController.ReducirCorduraGlobal(4);

            StartCoroutine(ReturnToWorld("DERROTA -4 DE CORDURA"));
        }
    }

    public void RegisterKill()
    {
        if (gameOver) return;

        kills++;

        Debug.Log("Enemigos eliminados: " + kills);

        UpdateUI();

        if (kills >= killsToWin)
        {
            StartCoroutine(ReturnToWorld("VICTORIA!"));
        }
    }

    void UpdateUI()
    {
        if (objectiveText != null)
        {
            objectiveText.text = "ELIMINA ENEMIGOS";
        }

        if (killsText != null)
        {
            int remaining = Mathf.Max(0, killsToWin - kills);
            killsText.text = remaining.ToString();
        }

        if (heartImages != null)
        {
            for (int i = 0; i < heartImages.Length; i++)
            {
                if (heartImages[i] != null)
                {
                    heartImages[i].enabled = i < lives;
                }
            }
        }
    }

    IEnumerator ReturnToWorld(string message)
    {
        if (gameOver) yield break;

        // Bloquear el juego.
        gameOver = true;

        // Pausar todos los objetos y movimientos.
        Time.timeScale = 0f;

        // Mostrar el resultado.
        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = message;
        }

        Debug.Log(message);

        // Esperar aunque el juego esté pausado.
        yield return new WaitForSecondsRealtime(returnDelay);

        // Restaurar el tiempo antes de cambiar de escena.
        Time.timeScale = 1f;

        SceneManager.LoadScene("World");
    }
}
