using UnityEngine;
using System.Collections.Generic;

public class InfiniteCoinSpawner : MonoBehaviour
{
    [Header("Prefab de moneda")]
    public Coin coinPrefab; // arrastra tu prefab de Coin aquí

    [Header("Jugador")]
    public Transform player;

    [Header("Distancia y rango de spawn")]
    public float spawnDistanceAhead = 15f;
    public float minY = -3f;
    public float maxY = 3f;

    [Header("Separación entre monedas")]
    public float minSpacing = 1f;
    public float maxSpacing = 3f;

    [Header("Pool")]
    public int poolSize = 20; // cuántas monedas crear al inicio

    private List<Coin> coinPool = new List<Coin>();
    private float nextSpawnX;

    void Start()
    {
        if (player == null || coinPrefab == null)
        {
            Debug.LogError("Jugador o Coin Prefab no asignado!");
            enabled = false;
            return;
        }

        nextSpawnX = player.position.x + spawnDistanceAhead;

        // Crear pool inicial
        for (int i = 0; i < poolSize; i++)
        {
            Coin newCoin = Instantiate(coinPrefab, Vector3.one * 1000f, Quaternion.identity); // lejos de la vista
            newCoin.gameObject.SetActive(false);
            coinPool.Add(newCoin);
        }
    }

    void Update()
    {
        // Mientras no haya monedas generadas delante del jugador
        while (nextSpawnX < player.position.x + spawnDistanceAhead)
        {
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        // Tomar la primera moneda inactiva del pool
        Coin coinToSpawn = coinPool.Find(c => !c.gameObject.activeInHierarchy);

        if (coinToSpawn != null)
        {
            float y = Random.Range(minY, maxY);
            Vector3 spawnPos = new Vector3(nextSpawnX, y, 0f);

            coinToSpawn.ResetCoin(spawnPos);
        }
        else
        {
            // Si no hay monedas libres, opcional: instanciar nuevas
            Coin newCoin = Instantiate(coinPrefab, Vector3.one * 1000f, Quaternion.identity);
            coinPool.Add(newCoin);

            float y = Random.Range(minY, maxY);
            Vector3 spawnPos = new Vector3(nextSpawnX, y, 0f);
            newCoin.ResetCoin(spawnPos);
        }

        // Calcular próxima posición X
        float spacing = Random.Range(minSpacing, maxSpacing);
        nextSpawnX += spacing;
    }
}
