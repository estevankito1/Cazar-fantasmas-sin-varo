using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Portal : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneName = "MiniGame";

    [Header("Dice Settings")]
    [Range(1, 6)]
    public int requiredRoll = 4;

    private bool playerInside = false;
    private bool isLoading = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playerInside || isLoading)
            return;

        playerInside = true;

        int diceRoll = Random.Range(1, 7);

        Debug.Log("Resultado del dado: " + diceRoll);

        if (diceRoll >= requiredRoll)
        {
            Debug.Log("¡Entraste al minijuego!");

            StartCoroutine(LoadMiniGame());
        }
        else
        {
            Debug.Log("No entraste al minijuego.");
        }
    }

    IEnumerator LoadMiniGame()
    {
        isLoading = true;

        AsyncOperation operation = SceneManager.LoadSceneAsync(
            sceneName,
            LoadSceneMode.Additive
        );

        while (!operation.isDone)
            yield return null;

        Scene miniGame = SceneManager.GetSceneByName(sceneName);

        if (!miniGame.IsValid() || !miniGame.isLoaded)
        {
            Debug.LogError("No se pudo cargar MiniGame.");
            isLoading = false;
            yield break;
        }

        SceneManager.SetActiveScene(miniGame);

        // Evitar que el portal vuelva a activarse.
        isLoading = false;

        WorldPauseController pauseController =
            FindFirstObjectByType<WorldPauseController>();

        if (pauseController != null)
        {
            pauseController.PauseWorld();
        }
        else
        {
            Debug.LogError(
                "Falta WorldPauseController en MiniGame."
            );
        }

        Debug.Log("Minijuego iniciado.");
    }

    public void ResetPortal()
    {
        playerInside = false;
        isLoading = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}
