using System;
using UnityEngine;

public class InputService : MonoBehaviour
{
    public float HorizontalInput { get; private set; }

    public event Action OnJumpPressed;

    private void Update()
    {
        HorizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnJumpPressed?.Invoke();
        }
    }
}