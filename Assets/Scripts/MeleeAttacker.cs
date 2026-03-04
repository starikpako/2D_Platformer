using UnityEngine;

public class MeleeAttacker : MonoBehaviour
{
    [SerializeField] private float _damage = 25f;
    [SerializeField] private float _attackCooldown = 1f;
    [SerializeField] private float _attackRadius = 1f;
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private LayerMask _targetLayer;

    private float _lastAttackTime;

    public void Attack()
    {
        if (Time.time - _lastAttackTime < _attackCooldown) return;

        _lastAttackTime = Time.time;

        Collider2D[] hits = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius, _targetLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out Health health))
            {
                health.TakeDamage(_damage);
            }
        }
    }
}