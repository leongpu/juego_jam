using UnityEngine;
using System.Collections.Generic;

public class Generator : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;       // tu jugador
    public GameObject prefab;      // prefab que quieres generar
    public float spawnY = 1f;      // altura Y donde aparecerá el objeto

    [Header("Ajustes de Generación")]
    public float minDistanceX = 2f; // distancia mínima entre objetos
    public float maxDistanceX = 5f; // distancia máxima entre objetos

    [Header("Opcional")]
    public float removeDistance = 15f; // distancia atrás del jugador para eliminar objetos viejos

    private float nextSpawnX;
    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Start()
    {
        if (player == null || prefab == null)
        {
            Debug.LogError("Asigna player y prefab en el inspector!");
            enabled = false;
            return;
        }

        nextSpawnX = player.position.x;
    }

    void Update()
    {
        // Generar nuevos objetos mientras el jugador se acerque al final
        while (player.position.x + maxDistanceX > nextSpawnX)
        {
            SpawnObject();
        }

        // Borrar objetos viejos detrás del jugador
        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            if (spawnedObjects[i] == null)
            {
                spawnedObjects.RemoveAt(i);
                continue;
            }

            if (player.position.x - spawnedObjects[i].transform.position.x > removeDistance)
            {
                Destroy(spawnedObjects[i]);
                spawnedObjects.RemoveAt(i);
            }
        }
    }

    void SpawnObject()
    {
        float distanceX = Random.Range(minDistanceX, maxDistanceX);
        Vector3 pos = new Vector3(nextSpawnX + distanceX, spawnY, 0f);

        GameObject newObj = Instantiate(prefab, pos, Quaternion.identity);
        spawnedObjects.Add(newObj);

        nextSpawnX += distanceX;
    }
}
