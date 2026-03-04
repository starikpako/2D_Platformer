using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField] private float _visionRadius = 5f;
    [SerializeField] private LayerMask _playerLayer;

    public Transform GetTarget()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, _visionRadius, _playerLayer);
        return hit != null ? hit.transform : null;
    }
}