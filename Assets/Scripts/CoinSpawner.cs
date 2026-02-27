using System.Collections;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Coin coinPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float startDelay = 2f;
    [SerializeField] private float repeatRate = 3f;

    private void Start()
    {
        if (coinPrefab != null && spawnPoints.Length > 0)
        {
            StartCoroutine(SpawnRoutine());
        }
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            SpawnCoin();
            yield return new WaitForSeconds(repeatRate);
        }
    }

    private void SpawnCoin()
    {
        int index = Random.Range(0, spawnPoints.Length);
        Instantiate(coinPrefab, spawnPoints[index].position, Quaternion.identity);
    }
}