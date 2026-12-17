using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("MovementSettings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float dashDistance = 3f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private string dashActionName = "Jump";

    private float horizontalInput;
    private float verticalInput;
    private float nextDashTime;

    private InputAction moveAction;
    private InputAction dashAction;

    void Start()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        if (playerInput != null && playerInput.actions != null)
        {
            moveAction = playerInput.actions.FindAction("Move", throwIfNotFound: false);
            dashAction = playerInput.actions.FindAction(dashActionName, throwIfNotFound: false);
        }
    }

    void Update()
    {
        Vector2 moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        horizontalInput = moveInput.x;
        verticalInput = moveInput.y;

        Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput);

        transform.Translate(moveDirection * (moveSpeed * Time.deltaTime), Space.World);

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (dashAction != null && dashAction.WasPressedThisFrame() && Time.time >= nextDashTime)
        {
            nextDashTime = Time.time + dashCooldown;
            transform.Translate(moveDirection * dashDistance, Space.World);
        }
    }
}