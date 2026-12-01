using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float maxHealth = 2f; // VIDA DEL ENEMY
    [SerializeField] BarController healthBar; // BARRA DE VIDA
    [SerializeField] GameObject explosionPrefab;

    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth; // INICIALIZACIÓN
        if (healthBar != null) // SEGURIDAD
        {
            healthBar.maxValue = maxHealth; // MÁXIMA VIDA
            healthBar.UpdateBar(currentHealth); // DIBUJA LA BARRA LLENA
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage; // TOMA EL DAÑO RECIBIDO
        if (currentHealth < 0f) currentHealth = 0f; // POR SI FUESE 0 LA VIDA

        if (healthBar != null) // SI QUEDA VIDA
        {
            healthBar.UpdateBar(currentHealth); // ACTUALIZA LA BARRA DE VIDA
        }

        if (currentHealth == 0f) // SI 0 VIDAS --> DESTRUYE EL ENEMY
        {
            if (explosionPrefab != null)
            {
                // INSTANCIA LA EXPLOSIÓN
                Instantiate(explosionPrefab, transform.position + Vector3.up, Quaternion.identity);
            }
            Destroy(gameObject); // DESTRUYE EL Enemy
        }
    }
}