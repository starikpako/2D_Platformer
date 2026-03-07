using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Item _prefab;
    [SerializeField] private float _spawnDelay = 2f;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(_spawnDelay);

        while (true)
        {
            Item newItem = Instantiate(_prefab, transform.position, Quaternion.identity);

            newItem.Collected += OnItemCollected;

            yield return new WaitForSeconds(_spawnDelay);
        }
    }

    private void OnItemCollected(Item item)
    {
        item.Collected -= OnItemCollected;
        Destroy(item.gameObject);
    }
}