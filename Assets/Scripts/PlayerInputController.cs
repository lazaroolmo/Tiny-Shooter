using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] float speed = 8f;
    [SerializeField] float jumpForce = 6f;

    [Header("Apuntado y Disparo")] // PARA EL INSPECTOR
    [SerializeField] LayerMask groundLayer;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;
    
    private Rigidbody rb;
    private Camera mainCamera;
    private Vector2 moveInput;
    private Vector2 mousePosition;
    private bool isJump;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Movimiento en X y Z manteniendo la velocidad vertical (gravedad/salto)
        // SE PONE EL moveInput.x (A y D) EN LA X
        // EN LA Y SE DEJA COMO ESTÁ
        // SE PONE EL moveInput.y (W y S) EL LA Z
        // PORQUE EN 2D LA Y ES ARRIBA/ABAJO, PERO EN 3D LA Y ES SALTAR
        rb.linearVelocity = new Vector3(moveInput.x * speed, rb.linearVelocity.y, moveInput.y * speed);

        if (isJump)
        {
            Jump();
        }

        Aim();

    }

    private void Jump()
    {
        // SI NO ESTÁ SUBIENDO NI CAYENDO (VELOCIDAD Y ~= 0)
        if (Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            // SALTA
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }

        // SE PONE A false PARA QUE NO SALTE INFINITAMENTE
        isJump = false;
    }

    private void Aim() // APUNTAR CON LA CÁMARA (NO ES EL DISPARO)
    {
        // LANZA UN RAYO INVISIBLE CON LA DIRECCIÓN DEL RATÓN
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        // SI CHOCA CON EL SUELO (Ground), EL PLAYER ROTA HACIA ESE PUNTO
        if (Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity, groundLayer))
        {
            // SE USA LA Y DEL PLAYER PARA QUE APUNTE A LA ALTURA DEL PECHO DEL MISMO
            Vector3 targetPoint = new Vector3(hitInfo.point.x, transform.position.y, hitInfo.point.z);
            transform.LookAt(targetPoint);
        }
        // SI APUNTAS AL VACÍO (NO CHOCA CON NINGÚN SUELO)
        else
        {
            // PLANO MATEMÁTICO HORIZONTAL JUSTO A LA ALTURA Y ACTUAL DEL PLAYER
            Plane aimPlane = new Plane(Vector3.up, transform.position);

            if (aimPlane.Raycast(ray, out float distance)) // DISTANCIA HASTA LLEGAR A ESE PUNTO
            {
                Vector3 targetPoint = ray.GetPoint(distance); // OBTIENE EL PUNTO EXACTO 3D
                targetPoint.y = transform.position.y;
                transform.LookAt(targetPoint); // FUERZA LA ALTURA DEL APUNTAMIENTO
            }
        }
    }

    private void Shoot()
    {
        // Instantiate CLONA UN OBJETO Y LO METE EN LA ESCENA
        // CLONAMOS DEL PREFAB Bullet, NACIENDO EN EL FirePoint
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }

    // RECIBE LOS EVENTOS DE WASD
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // RECIBE LOS EVENTOS DEL Space
    public void OnJump(InputValue value)
    {
        isJump = value.isPressed;
    }

    // RECIBE LOS EVENTOS DEL RATÓN
    public void OnMouseMove(InputValue value)
    {
        mousePosition = value.Get<Vector2>();
    }

    // RECIBE LOS EVENTOS DEL CLIC IZQUIERDO
    public void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            Shoot();
        }
    }
}