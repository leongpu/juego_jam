using UnityEngine;
using System.Collections.Generic;

public class HorizontalInfiniteGround : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject groundPrefab;  // prefab del suelo
    public Transform player;         // tu jugador

    [Header("Ajustes")]
    public int startPieces = 5;      // trozos iniciales
    public float groundLength = 10f; // ancho en X de cada trozo

    private List<GameObject> spawnedGrounds = new List<GameObject>();
    private float nextSpawnX = 0f;

    void Start()
    {
        if (groundPrefab == null || player == null)
        {
            Debug.LogError("Asigna groundPrefab y player en el inspector");
            enabled = false;
            return;
        }

        // Generar trozos iniciales
        for (int i = 0; i < startPieces; i++)
            SpawnGround();
    }

    void Update()
    {
        // Si el jugador se acerca al final del último trozo, generamos uno nuevo
        if (player.position.x + groundLength * 2f > nextSpawnX)
            SpawnGround();

        // Eliminar el trozo más antiguo si está muy atrás del jugador
        if (spawnedGrounds.Count > 0)
        {
            if (player.position.x - spawnedGrounds[0].transform.position.x > groundLength * 3f)
            {
                Destroy(spawnedGrounds[0]);
                spawnedGrounds.RemoveAt(0);
            }
        }
    }

    void SpawnGround()
    {
        Vector3 pos = new Vector3(nextSpawnX, groundPrefab.transform.position.y, 0f);
        GameObject newGround = Instantiate(groundPrefab, pos, Quaternion.identity);
        spawnedGrounds.Add(newGround);
        nextSpawnX += groundLength;
    }
}
