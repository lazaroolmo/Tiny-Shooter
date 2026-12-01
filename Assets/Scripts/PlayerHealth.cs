using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Image[] livesBar; // ARRAY DE TAMAÑO FIJO DE Image
    [Range(0, 5)]
    public int lives = 5;

    void Start()
    {
        UpdateLivesBar();
    }

    public void TakeDamage(int damage)
    {
        lives -= damage; // RESTA EL DAÑO RECIBIDO
        if (lives < 0) lives = 0; // EVITA QUE HAYA VIDAS NEGATIVAS

        UpdateLivesBar(); // REFRESCA LA INTERFAZ

        if (lives == 0) // SI TE QUEDAS SIN VIDAS
        {
            RestartLevel(); // REINICIO DE NIVEL
            Debug.Log("¡Sin vidas! Game Over.");
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateLivesBar()
    {
        for (int i = 0; i < livesBar.Length; i++)
        {
            if (i < lives) // ENCIENDE EL ICONO DE VIDA DE LAS VIDAS QUE TENGA
            {
                livesBar[i].gameObject.SetActive(true);
            }
            else // APAGA EL ICONO DE VIDA DE LAS VIDAS QUE PIERDA
            {
                livesBar[i].gameObject.SetActive(false);
            }
        }
    }
}