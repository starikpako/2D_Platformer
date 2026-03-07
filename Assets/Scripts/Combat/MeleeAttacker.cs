using UnityEngine;

public class MeleeAttacker : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _attackRadius = 1.5f;
    [SerializeField] private Transform _attackPoint; 
    [SerializeField] private LayerMask _targetLayer;   

    public float AttackRadius => _attackRadius;

    public void Attack()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius, _targetLayer);

        foreach (var target in targets)
        {
            if (target.TryGetComponent(out Health health))
            {
                health.TakeDamage(_damage);
            }
        }
    }
}