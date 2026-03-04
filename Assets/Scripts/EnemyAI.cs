using UnityEngine;

[RequireComponent(typeof(EnemyVision), typeof(EnemyPatrol))]
[RequireComponent(typeof(MeleeAttacker), typeof(Flipper))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float _chaseSpeed = 4f;
    [SerializeField] private float _attackDistance = 1.2f;

    private EnemyVision _vision;
    private EnemyPatrol _patrol;
    private MeleeAttacker _attacker;
    private Flipper _flipper;

    private void Awake()
    {
        _vision = GetComponent<EnemyVision>();
        _patrol = GetComponent<EnemyPatrol>();
        _attacker = GetComponent<MeleeAttacker>();
        _flipper = GetComponent<Flipper>();
    }

    private void Update()
    {
        Transform target = _vision.GetTarget();

        if (target != null)
        {
            _patrol.enabled = false;

            float sqrDistance = (target.position - transform.position).sqrMagnitude;
            float sqrAttackDistance = _attackDistance * _attackDistance;

            if (sqrDistance <= sqrAttackDistance)
            {
                _attacker.Attack();
            }
            else
            {
                Chase(target.position);
            }
        }
        else
        {
            _patrol.enabled = true;
        }
    }

    private void Chase(Vector3 targetPosition)
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, _chaseSpeed * Time.deltaTime);
        float direction = targetPosition.x - transform.position.x;
        _flipper.Rotate(direction);
    }
}