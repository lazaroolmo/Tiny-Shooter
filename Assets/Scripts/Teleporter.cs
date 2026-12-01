using UnityEngine;

public class Teleporter : MonoBehaviour
{
    // Transform DEL EMPTY DE DESTINO
    [SerializeField] Transform destination;

    private void OnTriggerEnter(Collider other)
    {
        // SI NO ES EL Player O NO TIENE DESTINO, CANCELA LA EJECUCIÓN
        if (!other.CompareTag("Player") || destination == null) return;

        // EJECUTA EL TELETRANSPORTE
        other.transform.position = destination.position;

        // CON EL Rigidbody HACE QUE LA VELOCIDAD SEA 0 (POR LA INERCIA) 
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
}