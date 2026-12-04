
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    private MiniGameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<MiniGameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy"))
            return;

        if (gameManager == null || gameManager.gameOver)
            return;

        DamageFlash damageFlash =
            other.GetComponentInParent<DamageFlash>();

        if (damageFlash == null)
        {
            Debug.LogWarning("El enemigo no tiene DamageFlash.");
            return;
        }

        // Evita que el mismo enemigo reciba varios golpes.
        Collider[] enemyColliders =
            damageFlash.GetComponentsInChildren<Collider>();

        foreach (Collider enemyCollider in enemyColliders)
            enemyCollider.enabled = false;

        gameManager.RegisterKill();

        damageFlash.FlashAndDestroy();
    }
}
