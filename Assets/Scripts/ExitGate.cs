using UnityEngine;

public class ExitGate : MonoBehaviour
{
    [SerializeField] Renderer gateRenderer;
    [SerializeField] Collider blockingCollider;
    [SerializeField] Material lockedMaterial;
    [SerializeField] Material openMaterial;

    private LevelManager levelManager;
    private bool isOpen = false;
    private bool levelCompleted = false;

    void Start()
    {
        // LOCALIZA EL LevelManager
        levelManager = FindAnyObjectByType<LevelManager>();

        // SI EN EL INSPECTOR NO ESTÁN VACÍOS
        if (gateRenderer != null && lockedMaterial != null)
        {
            gateRenderer.material = lockedMaterial; // ASIGNA EL MATERIAL
        }

        if (blockingCollider != null)
        {
            blockingCollider.enabled = true; // BLOQUEA FÍSICAMENTE PARA QUE EL Player NO SALGA ANTES DE TIEMPO
        }
    }

    public void OpenGate()
    {
        if (isOpen) return; // POR SI YA ESTÁ ABIERTA Y ALGUIEN PISA EL INTERRUPTOR

        isOpen = true; // ABRE LA PUERTA

        if (gateRenderer != null && openMaterial != null)
        {
            gateRenderer.material = openMaterial; // ASIGNA EL MATERIAL
        }

        if (blockingCollider != null)
        {
            blockingCollider.enabled = false; // QUITA EL BLOQUEO FÍSICO
        }

        if (levelManager != null)
        {
            levelManager.NotifyGateOpened(); // NOTIFICA DE LA APERTURA
        }
    }

    private void OnTriggerEnter(Collider other) // AL CHOCAR CON LA PUERTA
    {
        if (!other.CompareTag("Player")) return; // SI NO ES EL JUGADOR, NO HACE NADA

        if (isOpen && !levelCompleted)
        {
            levelCompleted = true;
            if (levelManager != null)
            {
                levelManager.CompleteLevel();
            }
        }
        else if (!isOpen) 
        {
            Debug.Log("Puerta cerrada. Recoge las monedas y activa el interruptor.");
        }
    }
}