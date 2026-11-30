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
        currentCoins += amount;
        UpdateUI();
    }

    public bool IsChallengeCompleted()
    {
        return currentCoins >= requiredCoins;
    }

    public int GetCurrentCoins()
    {
        return currentCoins;
    }

    public void NotifyGateOpened()
    {
        gateOpened = true;
        UpdateUI();
    }

    public void CompleteLevel()
    {
        Debug.Log("¡Nivel completado! Monedas conseguidas: " + currentCoins);
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Monedas: " + currentCoins + " / " + requiredCoins;
        }

        if (objectiveText != null)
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