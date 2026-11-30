using UnityEngine;

public class GateSwitch : MonoBehaviour
{
    [SerializeField] ExitGate targetGate;
    [SerializeField] Renderer buttonRenderer;
    [SerializeField] Material inactiveMaterial;
    [SerializeField] Material activatedMaterial;

    private LevelManager levelManager;
    private bool isActivated = false;

    void Start()
    {
        levelManager = FindAnyObjectByType<LevelManager>();

        if (buttonRenderer != null && inactiveMaterial != null)
        {
            buttonRenderer.material = inactiveMaterial;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isActivated || !other.CompareTag("Player")) return;

        if (levelManager != null && levelManager.IsChallengeCompleted())
        {
            isActivated = true;

            if (buttonRenderer != null)
            {
                if (activatedMaterial != null)
                {
                    buttonRenderer.material = activatedMaterial;
                }

                // Efecto visual de botón pulsado (se hunde ligeramente)
                buttonRenderer.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            }

            if (targetGate != null)
            {
                targetGate.OpenGate();
            }
        }
        else
        {
            Debug.Log("Te faltan monedas para activar el interruptor.");
        }
    }
}