using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Settings")]
    public string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Destroy(gameObject);
        }
    }
}