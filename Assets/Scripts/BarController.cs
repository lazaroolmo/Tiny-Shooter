using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    private Slider bar;
    public float maxValue; // BARRA AL MÁXIMO

    void Awake()
    {
        bar = GetComponent<Slider>();
    }

    public void UpdateBar(float points)
    {
        // points SON LAS VIDAS REALES QUE LE QUEDAN
        bar.value = points / maxValue; // NORMALIZA EN UN RANGO DE 0 A 1
    }
}