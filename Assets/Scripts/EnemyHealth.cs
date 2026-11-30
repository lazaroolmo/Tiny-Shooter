using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float maxHealth = 2f; // VIDA DEL ENEMY
    [SerializeField] BarController healthBar;
    [SerializeField] GameObject explosionPrefab;

    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth; // INICIALIZACIÓN
        if (healthBar != null) // SEGURIDAD
        {
            healthBar.maxValue = maxHealth;
            healthBar.UpdateBar(currentHealth); // DIBUJA LA BARRA LLENA
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0f) currentHealth = 0f;

        if (healthBar != null)
        {
            healthBar.UpdateBar(currentHealth);
        }

        if (currentHealth == 0f) // SI 0 VIDAS --> DESTRUYE EL ENEMY
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position + Vector3.up, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}