
using UnityEngine;
using UnityEngine.UI;

public class DroneHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthBar;
    public GameObject gameOverText;
    public GameObject restartButton;
    public GameObject explosionPrefab;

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

        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0f);

        Debug.Log("Drone Health: " + currentHealth);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        if (currentHealth <= 0f)
        {
            isDestroyed = true;

            Debug.Log("Drone Destroyed!");


            if (explosionPrefab != null)
{
    Instantiate(
        explosionPrefab,
        transform.position,
        Quaternion.identity
    );
}

            if (gameOverText != null)
            {
                gameOverText.SetActive(true);
            }

            if (restartButton != null)
            {
                restartButton.SetActive(true);
            }

            Destroy(gameObject);
        }
    }
}
