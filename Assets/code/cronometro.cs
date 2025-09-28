using UnityEngine;
using TMPro; // necesario para TextMeshPro

public class Cronometro : MonoBehaviour
{
    [Header("Referencia al texto TMP")]
    public TextMeshProUGUI textoCronometro;

    [Header("Configuración")]
    public bool iniciarAutomatico = true; // que empiece solo
    public bool enMarcha = false;         // estado del cronómetro

    private float tiempoTranscurrido = 0f;

    void Start()
    {
        if (iniciarAutomatico)
        {
            enMarcha = true;
        }
    }

    void Update()
    {
        if (enMarcha)
        {
            tiempoTranscurrido += Time.deltaTime; // suma segundos reales
            ActualizarTexto();
        }
    }

    void ActualizarTexto()
    {
        // Convierte segundos a mm:ss
        int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60f);
        int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60f);
        textoCronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }

    // Llamables desde otros scripts o botones:
    public void Reiniciar()
    {
        tiempoTranscurrido = 0f;
        ActualizarTexto();
    }

    public void Pausar()
    {
        enMarcha = false;
    }

    public void Reanudar()
    {
        enMarcha = true;
    }
}
