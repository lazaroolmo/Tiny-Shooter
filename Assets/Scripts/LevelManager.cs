using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    [Header("Desafío del nivel")]
    [SerializeField] int requiredCoins = 3;

    [Header("Interfaz")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text objectiveText;

    private int currentCoins = 0;
    private bool gateOpened = false;

    void Start()
    {
        UpdateUI();
    }

    public void AddCoin(int amount)
    {
        currentCoins += amount; // AÑADE MONEDA
        UpdateUI(); // ACTUALIZA LA INTERFAZ DE USUARIO
    }

    public bool IsChallengeCompleted()
    {
        return currentCoins >= requiredCoins; // BOOLEANO SI CONSIGUES LAS MONEDAS OBJETIVO
    }

    public int GetCurrentCoins() // DEVUELVE LAS MONEDAS ACTUALES
    {
        return currentCoins;
    }

    public void NotifyGateOpened() // ABRE LA PUERTA
    {
        gateOpened = true;
        UpdateUI();
    }

    public void CompleteLevel() // MENSAJE DE NIVEL COMPLETADO
    {
        Debug.Log("¡Nivel completado! Monedas conseguidas: " + currentCoins);
    }

    void UpdateUI()
    {
        if (scoreText != null) // SI HAY MONEDAS OBJETIVO
        {
            scoreText.text = "Monedas: " + currentCoins + " / " + requiredCoins; // MUESTRO LAS MONEDAS
        }

        if (objectiveText != null) // SI HAY TEXTO DE OBJETIVO
        {
            if (gateOpened)
            {
                objectiveText.text = "Objetivo: ¡Cruza la puerta verde!";
            }
            else if (IsChallengeCompleted())
            {
                objectiveText.text = "Objetivo: Activa el interruptor";
            }
            else
            {
                objectiveText.text = "Objetivo: Recoge " + requiredCoins + " monedas";
            }
        }
    }
}