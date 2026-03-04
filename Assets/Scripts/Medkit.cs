using UnityEngine;

public class Medkit : MonoBehaviour
{
    [SerializeField] private float _healAmount = 25f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Health health) && collision.GetComponent<PlayerMover>() != null)
        {
            health.Heal(_healAmount);
            Destroy(gameObject);
        }
    }
}