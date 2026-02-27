using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject coinPrefab;
    public Transform[] spawnPoints;
    public float startDelay = 2f;
    public float repeatRate = 3f;

    private void Start()
    {
        if (coinPrefab != null && spawnPoints.Length > 0)
        {
            InvokeRepeating(nameof(SpawnObject), startDelay, repeatRate);
        }
    }

    private void SpawnObject()
    {
        int index = Random.Range(0, spawnPoints.Length);
        Instantiate(coinPrefab, spawnPoints[index].position, Quaternion.identity);
    }
}