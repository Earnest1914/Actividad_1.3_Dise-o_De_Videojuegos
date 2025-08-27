using UnityEngine;
using TMPro;

public class HolaMundoPantalla : MonoBehaviour
{
    public TextMeshProUGUI textoUI; 

    void Start()
    {
        textoUI.text = "Hola mundo";
    }
}