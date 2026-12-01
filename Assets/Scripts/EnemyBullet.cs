using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] float speed = 15f; // VELOCIDAD BALA
    [SerializeField] float lifeTime = 3f; // TIEMPO ANTES DE DESTRUCCIÓN

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        // DISPARO EN LÍNEA RECTA
        rb.linearVelocity = transform.forward * speed;
        
        // DESTRUCCIÓN POR TIEMPO SI NO CHOCA CON NADA
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // IGNORA LOS TRIGGER Y A SU PROPIO COLLIDER
        if (!other.CompareTag("Enemy") && !other.isTrigger)
        {
            // SI LE DA AL Player
            if (other.CompareTag("Player"))
            {
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(1);
                }
                Debug.Log("¡El enemigo te ha dado!");
            }

            Destroy(gameObject); // DESTRUYE LA BALA CON EL CHOQUE
        }
    }
}