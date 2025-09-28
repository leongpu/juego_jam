using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Sonido y puntos")]
    public AudioClip coinSound;
    public int pointsToAdd = 1;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (other.CompareTag("Player"))
        {
            collected = true;

            // Sumar puntos
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player != null)
                player.AddPoints(pointsToAdd);

            // Reproducir sonido
            if (coinSound != null)
                AudioSource.PlayClipAtPoint(coinSound, transform.position, 1f);

            // Desactivar moneda
            gameObject.SetActive(false);
        }
    }

    // Reiniciar moneda para reutilizar (pool)
    public void ResetCoin(Vector3 spawnPosition)
    {
        collected = false;
        transform.position = spawnPosition;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        gameObject.SetActive(true);
    }
}
