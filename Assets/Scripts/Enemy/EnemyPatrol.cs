using UnityEngine;

[RequireComponent(typeof(Flipper))]
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _stopDistance = 0.1f;

    [SerializeField] private Transform _pointA;
    [SerializeField] private Transform _pointB;

    private Vector3 _targetPosition;
    private Flipper _flipper;

    private void Awake()
    {
        _flipper = GetComponent<Flipper>();
    }

    private void Start()
    {
        _targetPosition = _pointA.position;
        UpdateDirection();
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _speed * Time.deltaTime);

        if ((_targetPosition - transform.position).sqrMagnitude < (_stopDistance * _stopDistance))
        {
            ChangeTarget();
        }
    }

    private void ChangeTarget()
    {
        _targetPosition = _targetPosition == _pointA.position ? _pointB.position : _pointA.position;
        UpdateDirection();
    }

    private void UpdateDirection()
    {
        float direction = _targetPosition.x - transform.position.x;
        _flipper.Rotate(direction);
    }
}