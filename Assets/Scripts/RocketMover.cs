using UnityEngine;

public class RocketMover : MonoBehaviour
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
        // DESTRUCCIÓN CON CUALQUIER CHOQUE, MENOS EL PLAYER Y OTRO TRIGGER
        // CHOQUE CON EL PLAYER --> DA FALLOS AL DISPARAR Y MOVERTE EN ESA DIRECCIÓN
        // CHOQUE CON OTRO TRIGGER --> POR EJEMPLO CON LAS MONEDAS
        if (!other.CompareTag("Player") && !other.isTrigger)
        {
            // CHOQUE CON ENEMY --> LE RESTA 1 VIDA
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(1);
                }
            } 
            Destroy(gameObject); // DESTRUYE CON EL CHOQUE
        }
    }
}