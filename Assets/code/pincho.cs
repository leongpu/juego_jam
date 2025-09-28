using UnityEngine;
using UnityEngine.SceneManagement;

public class Pincho : MonoBehaviour
{
    [Header("Jugador que puede morir")]
    public GameObject player; // Asigna aquí tu jugador desde el Inspector

    [Header("Número de la escena destino")]
    public int sceneToLoad = 2; // Escena 2

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == player)
        {
            SceneManager.LoadScene(sceneToLoad);
            Debug.Log("El jugador ha tocado un pincho! Cambiando a la escena " + sceneToLoad);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == player)
        {
            SceneManager.LoadScene(sceneToLoad);
            Debug.Log("El jugador ha tocado un pincho! Cambiando a la escena " + sceneToLoad);
        }
    }
}
