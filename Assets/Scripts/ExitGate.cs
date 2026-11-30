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
        levelManager = FindAnyObjectByType<LevelManager>();

        if (gateRenderer != null && lockedMaterial != null)
        {
            gateRenderer.material = lockedMaterial;
        }

        if (blockingCollider != null)
        {
            blockingCollider.enabled = true;
        }
    }

    public void OpenGate()
    {
        if (isOpen) return;

        isOpen = true;

        if (gateRenderer != null && openMaterial != null)
        {
            gateRenderer.material = openMaterial;
        }

        if (blockingCollider != null)
        {
            blockingCollider.enabled = false;
        }

        if (levelManager != null)
        {
            levelManager.NotifyGateOpened();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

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