using UnityEngine;

[RequireComponent(typeof(InputService), typeof(PlayerMover))]
[RequireComponent(typeof(Flipper), typeof(GroundChecker))]
public class Player : MonoBehaviour
{
    private InputService _inputService;
    private PlayerMover _playerMover;
    private Flipper _flipper;
    private GroundChecker _groundChecker;

    private void Awake()
    {
        _inputService = GetComponent<InputService>();
        _playerMover = GetComponent<PlayerMover>();
        _flipper = GetComponent<Flipper>();
        _groundChecker = GetComponent<GroundChecker>();
    }

    private void OnEnable()
    {
        _inputService.OnJumpPressed += TryJump;
    }

    private void OnDisable()
    {
        _inputService.OnJumpPressed -= TryJump;
    }

    private void FixedUpdate()
    {
        float moveInput = _inputService.HorizontalInput;

        _playerMover.Move(moveInput);
        _flipper.CheckAndFlip(moveInput);
    }

    private void TryJump()
    {
        if (_groundChecker.IsGrounded())
        {
            _playerMover.Jump();
        }
    }
}