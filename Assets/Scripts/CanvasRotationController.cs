using UnityEngine;

public class CanvasRotationController : MonoBehaviour
{
    void Update()
    {
        // LA BARRA SIEMPRE SE MOSTRARÁ FRENTE A LA CÁMARA
        transform.rotation = Camera.main.transform.rotation;
    }
}