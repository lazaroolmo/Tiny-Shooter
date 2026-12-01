using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 90f;
    [SerializeField] int coinValue = 1;

    private LevelManager levelManager;
    private bool collected = false;

    void Start()
    {
        levelManager = FindAnyObjectByType<LevelManager>();
    }

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f); // ROTACIÓN CONSTANTE
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!collected && other.CompareTag("Player"))
        {
            collected = true; // MONEDA OBTENIDA

            if (levelManager != null)
            {
                levelManager.AddCoin(coinValue); // AÑADE LA MONEDA Y SU VALOR
            }

            Destroy(gameObject); // DESTUYE LA MONEDA
        }
    }
}