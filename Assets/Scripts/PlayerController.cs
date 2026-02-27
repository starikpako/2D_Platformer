using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(InputService), typeof(Flipper))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rigidBody2D;
    private InputService inputService;
    private Flipper flipper;
    private bool isGrounded;

    private void Start()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
        inputService = GetComponent<InputService>();
        flipper = GetComponent<Flipper>();

        inputService.OnJumpPressed += Jump;
    }

    private void OnDestroy()
    {
        if (inputService != null)
        {
            inputService.OnJumpPressed -= Jump;
        }
    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
    }

    private void FixedUpdate()
    {
        float moveInput = inputService.HorizontalInput;

        rigidBody2D.linearVelocity = new Vector2(moveInput * moveSpeed, rigidBody2D.linearVelocity.y);

        // ������ ��������
        flipper.CheckAndFlip(moveInput);
    }

    private void Jump()
    {
        if (isGrounded)
        {
            rigidBody2D.linearVelocity = new Vector2(rigidBody2D.linearVelocity.x, jumpForce);
        }
    }
}