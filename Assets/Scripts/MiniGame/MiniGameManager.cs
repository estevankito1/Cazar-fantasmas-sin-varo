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
    public string worldSceneName = "World";
    public string miniGameSceneName = "MiniGame";
    public float returnDelay = 2f;

    public bool gameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (resultText != null)
            resultText.gameObject.SetActive(false);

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
            VisibilityController.ReducirCorduraGlobal(2);

            StartCoroutine(
                ReturnToWorld("DERROTA -2 DE CORDURA")
            );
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
            StartCoroutine(ReturnToWorld("¡VICTORIA!"));
        }
    }

    void UpdateUI()
    {
        if (objectiveText != null)
            objectiveText.text = "ELIMINA ENEMIGOS";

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
                    heartImages[i].enabled = i < lives;
            }
        }
    }

    
IEnumerator ReturnToWorld(string message)
{
    if (gameOver) yield break;

    gameOver = true;

    Time.timeScale = 0f;

    if (resultText != null)
    {
        resultText.gameObject.SetActive(true);
        resultText.text = message;
    }

    Debug.Log("Resultado: " + message);

    yield return new WaitForSecondsRealtime(returnDelay);

    // Guardar la escena donde está este administrador.
    Scene miniGameScene = gameObject.scene;

    // Buscar World.
    Scene worldScene = SceneManager.GetSceneByName(worldSceneName);

    if (!worldScene.IsValid() || !worldScene.isLoaded)
    {
        Debug.LogError("ERROR: World no está cargada.");
        Time.timeScale = 1f;
        yield break;
    }

    // Restaurar el mundo.
    WorldPauseController pauseController =
        WorldPauseController.Instance;

    if (pauseController == null)
    {
        Debug.LogError("ERROR: No existe WorldPauseController.");
    }
    else
    {
        pauseController.ResumeWorld();
    }

    // Asegurar que World sea la escena activa.
    SceneManager.SetActiveScene(worldScene);

    // Restaurar el tiempo.
    Time.timeScale = 1f;

    Debug.Log("Descargando escena: " + miniGameScene.name);

    // Descargar la escena del minijuego.
    if (miniGameScene.IsValid() && miniGameScene.isLoaded)
    {
        AsyncOperation unload =
            SceneManager.UnloadSceneAsync(miniGameScene);

        if (unload == null)
        {
            Debug.LogError("No se pudo iniciar la descarga de MiniGame.");
            yield break;
        }

        yield return unload;

        Debug.Log("MiniGame descargado correctamente.");
    }

    Debug.Log("Regreso completado. Estás nuevamente en World.");
}

}
