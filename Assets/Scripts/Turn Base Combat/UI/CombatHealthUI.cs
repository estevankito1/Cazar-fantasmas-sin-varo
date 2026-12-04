
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CombatHealthUI : MonoBehaviour
{
    [Header("Characters")]
    public NewHealthComponent player;
    public NewHealthComponent enemy;

    [Header("Health Bars")]
    public Slider playerHealthBar;
    public Slider enemyHealthBar;

    [Header("Health Text")]
    public TMP_Text playerHealthText;
    public TMP_Text enemyHealthText;

    private void Start()
    {
        UpdateHealthUI();
    }

    private void Update()
    {
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (player != null)
        {
            playerHealthBar.maxValue = player.maxHealth;
            playerHealthBar.value = player.currentHealth;

            playerHealthText.text =
                player.currentHealth + " / " + player.maxHealth;
        }

        if (enemy != null)
        {
            enemyHealthBar.maxValue = enemy.maxHealth;
            enemyHealthBar.value = enemy.currentHealth;

            enemyHealthText.text =
                enemy.currentHealth + " / " + enemy.maxHealth;
        }
    }
}
