

using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Settings")]
    public float speed = 3f;

    private Transform player;
    private MiniGameManager gameManager;
    private DamageFlash playerDamageFlash;
    private bool hasAttacked = false;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerDamageFlash =
                playerObject.GetComponent<DamageFlash>();
        }

        gameManager = FindFirstObjectByType<MiniGameManager>();
    }

    void Update()
    {
        if (player == null || gameManager == null ||
            gameManager.gameOver)
            return;

        Vector3 target = player.position;
        target.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasAttacked) return;

        if (other.CompareTag("Player"))
        {
            hasAttacked = true;

            if (gameManager != null && !gameManager.gameOver)
            {
                gameManager.TakeDamage();

                if (playerDamageFlash != null)
                    playerDamageFlash.Flash();
            }

            Destroy(gameObject);
        }
    }
}
