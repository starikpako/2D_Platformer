using UnityEngine;

[RequireComponent(typeof(InputService), typeof(MeleeAttacker))]
public class PlayerCombat : MonoBehaviour
{
    private InputService _inputService;
    private MeleeAttacker _meleeAttacker;

    private void Awake()
    {
        _inputService = GetComponent<InputService>();
        _meleeAttacker = GetComponent<MeleeAttacker>();
    }

    private void OnEnable()
    {
        _inputService.AttackPressed += TryAttack;
    }

    private void OnDisable()
    {
        _inputService.AttackPressed -= TryAttack;
    }

    private void TryAttack()
    {
        _meleeAttacker.Attack();
    }
}