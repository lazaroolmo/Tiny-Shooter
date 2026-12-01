using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] string nextSceneName; // AL PASAR DE NIVEL 1 A NIVEL 2
    [SerializeField] GameObject victoryUI; // AL SUPERAR EL NIVEL 2

    private void Awake()
    {
        Time.timeScale = 1f; // ESCALA DE TIEMPO A VELOCIDAD NORMAL
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return; // POR SI NO ES EL Player

        if (!string.IsNullOrEmpty(nextSceneName)) // SI HAY ALGO EN nextSceneName
        {
            SceneManager.LoadScene(nextSceneName); // LOADEA LA ESCENA EN CUESTIÓN
        }
        else if (victoryUI != null) // SI HAY ALGO EN victoryUI
        {
            victoryUI.SetActive(true); // ACTIVA EL TEXTO DE VICTORIA
            Time.timeScale = 0f; // DETIENE EL TIEMPO
        }
    }
}