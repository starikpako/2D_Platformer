using System;
using UnityEngine;

public class InputService : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const KeyCode JumpKey = KeyCode.Space;

    public event Action JumpPressed;

    public float HorizontalInput { get; private set; }

    private void Update()
    {
        HorizontalInput = Input.GetAxisRaw(HorizontalAxis);

        if (Input.GetKeyDown(JumpKey))
        {
            JumpPressed?.Invoke();
        }
    }
}