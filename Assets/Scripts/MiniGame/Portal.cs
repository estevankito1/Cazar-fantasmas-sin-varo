using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneName = "MiniGame";

    [Header("Dice Settings")]
    [Range(1, 6)]
    public int requiredRoll = 4;

    private bool playerInside = false;
    private string m_Id;

    private void Awake()
    {
        Vector3 p = transform.position;
        m_Id = $"{gameObject.scene.name}_{p.x:F2}_{p.y:F2}_{p.z:F2}";
    }

    private void Start()
    {
        // Si vengo de este portal, no tirar el dado hasta que el jugador salga del cubo
        if (GameState.LastMinigameTriggerId == m_Id)
        {
            playerInside = true;
            GameState.LastMinigameTriggerId = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playerInside)
            return;

        playerInside = true;

        int diceRoll = Random.Range(1, 7);

        Debug.Log("Resultado del dado: " + diceRoll);

        if (diceRoll >= requiredRoll)
        {
            PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
            if (player == null) return;

            // Posición y rotación exactas donde estás ahora
            GameState.SavePlayer(player.transform.position, player.transform.rotation);
            GameState.LastMinigameTriggerId = m_Id;

            Debug.Log("¡Entraste al minijuego!");
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.Log("No entraste al minijuego. Puedes volver a intentarlo.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            Debug.Log("Puedes volver a intentar entrar.");
        }
    }
}