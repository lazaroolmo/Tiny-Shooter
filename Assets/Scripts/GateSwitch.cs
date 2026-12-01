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

        if (buttonRenderer != null && inactiveMaterial != null) // SI TIENE ASIGNADO EN EL INSPECTOR EL BOTÓN
        {
            buttonRenderer.material = inactiveMaterial; // LE ASIGNA EL MATERIAL DE INACTIVO AL INICIO
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isActivated || !other.CompareTag("Player")) return; // NO HACE NADA

        if (levelManager != null && levelManager.IsChallengeCompleted())
        {
            isActivated = true; // ACTIVA EL INTERRUPTOR

            if (buttonRenderer != null) // SI HAY BOTÓN FÍSICO
            {
                if (activatedMaterial != null)
                {
                    buttonRenderer.material = activatedMaterial; // ASIGNA EL MATERIAL ACTIVADO
                }

                // EFECTO VISUAL DE HUNDIMIENTO DE BOTÓN
                buttonRenderer.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            }

            if (targetGate != null)
            {
                targetGate.OpenGate(); // LLAMA A ABRIR LA PUERTA
            }
        }
        else
        {
            Debug.Log("Te faltan monedas para activar el interruptor.");
        }
    }
}