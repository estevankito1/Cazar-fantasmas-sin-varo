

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
    private bool waitingForExit = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playerInside || isLoading || waitingForExit)
            return;

        playerInside = true;

        int diceRoll = Random.Range(1, 7);

        Debug.Log("Resultado del dado: " + diceRoll);

        if (diceRoll >= requiredRoll)
        {
            Debug.Log("¡Entraste al minijuego!");

            waitingForExit = true;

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
            waitingForExit = false;
            yield break;
        }

        SceneManager.SetActiveScene(miniGame);

        isLoading = false;

        WorldPauseController pauseController =
            WorldPauseController.Instance;

        if (pauseController != null)
        {
            pauseController.PauseWorld();
        }
        else
        {
            Debug.LogError("Falta WorldPauseController en MiniGame.");
        }

        Debug.Log("Minijuego iniciado.");
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            waitingForExit = false;

            Debug.Log("Puedes volver a intentar entrar.");
        }
    }
}
