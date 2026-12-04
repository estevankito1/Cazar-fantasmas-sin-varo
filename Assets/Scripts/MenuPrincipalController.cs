
using UnityEngine;

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void IniciarJuego()
    {
        GameState.ResetAll();

        VisibilityController.corduraPersistente = 10;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            "Scenes/World",
            LoadSceneMode.Single
        );
    }

    public void SalirJuego()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
