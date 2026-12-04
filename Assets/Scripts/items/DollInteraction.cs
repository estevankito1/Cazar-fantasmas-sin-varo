using UnityEngine.SceneManagement;
using UnityEngine;

public class DollInteraction : MonoBehaviour
{
    public NewCombatManager combatManager;

    public void Interact()
    {
        Debug.Log("¡Has encontrado la muñeca! Comienza el combate.");

        SceneManager.LoadScene("FinalCombat");

        if (combatManager != null)
        {
            combatManager.StartCombat();
           // Destroy(gameObject);
        }
    }
}
