using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Detección y Combate")]
    [SerializeField] float detectionRange = 22f;
    [SerializeField] float attackRange = 9f; // > Stopping Distance (7)

    [Header("Disparo")]
    [SerializeField] GameObject enemyBulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 1.5f; // DISPARAN CADA 1'5s

    private NavMeshAgent agent;
    private PlayerInputController player;
    //private float fireTimer;

    void Awake() // PARA INICIALIZAR REFERENCIAS PROPIAS
    {
        agent = GetComponent<NavMeshAgent>(); // ASIGNA LAS COMPONENTES DE NavMesh
    }

    void Start() // CONECTAR OBJETOS EXTERNOS (BUSCAR AL PLAYER)
    {
        // BUSCA EL PLAYER
        player = FindAnyObjectByType<PlayerInputController>();
        // ARRANCA LA CORRUTINA DE GESTIONAR EL RITMO DE DISPARO
        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        if (player == null) return; // POR SEGURIDAD

        // BUSCA LA DISTANCIA AL Player
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        
        // SI EL PLAYER ESTÁ EN ZONA DE PERSECUCIÓN
        if (distanceToPlayer <= detectionRange)
        {
            // PERSIGUE USANDO EL NavMesh HASTA LA Stopping Distance (RUTA ÓPTIMA)
            agent.SetDestination(player.transform.position);

            // MIRA HACIA EL PLAYER (LA Y SE MANTIENE PARA QUE SEA IGUAL)
            Vector3 targetPoint = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
            transform.LookAt(targetPoint);
        }

        // SI EL PLAYER SE ALEJA DE SU ZONA DE PERSECUCIÓN, DEJA DE SEGUIRTE
        else if (agent.hasPath) // SI SIGUIESE TENIENDO UNA RUTA ÓPTIMA
        {
            agent.ResetPath(); // LA RESETEA
        }
    }

    IEnumerator FireRoutine() 
    {
        // IEnumerator NO EJECUTA TODAS LAS LÍNEAS DE GOLPE
        // EN CAMBIO, PUEDE PAUSAR EN MITAD Y DEVOLVERLE EL CONTROL A UNITY
        while (player != null) // MIENTRAS EL PLAYER EXISTA
        {
            // PAUSA ESTA CORUTINA DURANTE fireRate
            yield return new WaitForSeconds(fireRate);

            if (player != null) // DOBLE SEGURIDAD
            {
                // CALCULA LA DISTANCIA OTRA VEZ
                float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
                
                // SI ESTÁ EN RANGO DE DISPARO
                if (distanceToPlayer <= attackRange)
                {
                    // CREA EL CLON DE LA EnemyBullet
                    Instantiate(enemyBulletPrefab, firePoint.position, firePoint.rotation);
                }
            }
        }
    }

    // AYUDAS VISUALES PARA DEPURAR
    private void OnDrawGizmosSelected()
    {
        // AYUDA VISUAL PARA EL RANGO DE DETECCIÓN
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // AYUDA VISUAL PARA EL RANGO DE ATAQUE
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}