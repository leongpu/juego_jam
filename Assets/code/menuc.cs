using UnityEngine;
using UnityEngine.SceneManagement;

public class ClickableImage : MonoBehaviour
{
    [Header("Índice de la escena a cargar desde Build Settings")]
    public int sceneIndex = 1; // 0 = menú, 1 = juego

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        // Conseguimos el SpriteRenderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("ClickableImage necesita un SpriteRenderer en este GameObject.");
        }
        else
        {
            // Asegura que se vea desde el inicio
            spriteRenderer.enabled = true;
        }

        // Asegura que haya un Collider2D para detectar clics
        if (GetComponent<Collider2D>() == null)
        {
            gameObject.AddComponent<BoxCollider2D>();
        }
    }

    void OnMouseDown()
    {
        if (spriteRenderer != null)
        {
            // Carga la escena usando el índice en Build Settings
            if (sceneIndex >= 0 && sceneIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(sceneIndex);
            }
            else
            {
                Debug.LogError("Índice de escena inválido. Comprueba Build Settings.");
            }
        }
    }
}
