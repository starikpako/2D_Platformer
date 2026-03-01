using System.Collections;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private Coin _coinPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _startDelay = 2f;
    [SerializeField] private float _repeatRate = 3f;

    private void Start()
    {
        if (_coinPrefab != null && _spawnPoints.Length > 0)
        {
            StartCoroutine(SpawnRoutine());
        }
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds startWait = new WaitForSeconds(_startDelay);
        WaitForSeconds repeatWait = new WaitForSeconds(_repeatRate);

        yield return startWait;

        while (enabled)
        {
            SpawnCoin();
            yield return repeatWait;
        }
    }

    private void SpawnCoin()
    {
        int index = Random.Range(0, _spawnPoints.Length);
        Instantiate(_coinPrefab, _spawnPoints[index].position, Quaternion.identity);
    }
}