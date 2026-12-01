using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // ASIGNA A LA VARIABLE LA ESCENA ACTUAL
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            // LOADEA LA ESCENA DE LA VARIABLE
            SceneManager.LoadScene(currentScene);
        }
    }
}