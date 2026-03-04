using System;
using UnityEngine;

public class InputService : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const KeyCode JumpKey = KeyCode.Space;
    private const KeyCode AttackKey = KeyCode.F;
    private const int LeftMouseButton = 0;

    public event Action JumpPressed;
    public event Action AttackPressed;

    public float HorizontalInput { get; private set; }

    private void Update()
    {
        HorizontalInput = Input.GetAxisRaw(HorizontalAxis);

        if (Input.GetKeyDown(JumpKey))
        {
            JumpPressed?.Invoke();
        }

        if (Input.GetKeyDown(AttackKey) || Input.GetMouseButtonDown(LeftMouseButton))
        {
            AttackPressed?.Invoke();
        }
    }
}