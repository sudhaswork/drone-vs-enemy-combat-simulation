
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Health")]
    public float maxHealth = 100f;
    public Slider healthBar;

    private float currentHealth;
    private bool isDestroyed = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0f);

        Debug.Log("Enemy Health: " + currentHealth);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        if (currentHealth <= 0f)
        {
            isDestroyed = true;

            Debug.Log("Enemy Destroyed!");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterEnemyDestroyed();
            }

            Destroy(gameObject);
        }
    }
}
