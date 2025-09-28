using UnityEngine;

public class Comprador : MonoBehaviour
{
    [Header("Precio")]
    public int precio = 5;
    public int tiempoW;
     PlayerController2D player;
    public Timer temporizador;
    void Start()
    {
        player = GameObject.FindObjectOfType<PlayerController2D>().GetComponent<PlayerController2D>();
        temporizador = GameObject.FindObjectOfType<Timer>().GetComponent<Timer>();

     }

   
    public void OnClick()
    {

        if(player.puntos >= precio)
        {
         player.puntos = player.puntos - precio;
         temporizador.currentTime = temporizador.currentTime +tiempoW;
        }

    }
}
