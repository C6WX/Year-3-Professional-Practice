using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class Player : MonoBehaviour
{
    [Header("MovementSettings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float dashDistance = 3f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string dashActionName = "Dash";

    private float nextDashTime;
    private Vector3 lastMoveDirection = Vector3.forward;

    private PlayerInput playerInput;
    private Rigidbody rb;
    private InputAction moveAction;
    private InputAction dashAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        BindActions();
        if (dashAction != null)
        {
            dashAction.performed += OnDashPerformed;
        }
    }

    private void OnDisable()
    {
        if (dashAction != null)
        {
            dashAction.performed -= OnDashPerformed;
        }
    }

    public float RemainingDashCooldown()
    {
        if (dashCooldown <= 0f || Time.time >= nextDashTime)
        {
            return 0f;
        }

        float remaining = nextDashTime - Time.time;
        return Mathf.Clamp01(remaining / dashCooldown);
    }

    private void BindActions()
    {
        if (playerInput == null || playerInput.actions == null)
        {
            return;
        }

        InputActionMap map = string.IsNullOrEmpty(actionMapName)
            ? playerInput.currentActionMap
            : playerInput.actions.FindActionMap(actionMapName, throwIfNotFound: false);

        if (map != null)
        {
            moveAction = map.FindAction(moveActionName, throwIfNotFound: false);
            dashAction = map.FindAction(dashActionName, throwIfNotFound: false);
        }
        else
        {
            moveAction = playerInput.actions.FindAction(moveActionName, throwIfNotFound: false);
            dashAction = playerInput.actions.FindAction(dashActionName, throwIfNotFound: false);
        }

        moveAction?.Enable();
        dashAction?.Enable();
    }

    private void Update()
    {
        Vector2 moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        if (moveDirection.sqrMagnitude > 1f)
        {
            moveDirection.Normalize();
        }

        transform.Translate(moveDirection * (moveSpeed * Time.deltaTime), Space.World);

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            lastMoveDirection = moveDirection;
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    // Optional support if PlayerInput Behavior is set to Send Messages / Broadcast Messages
    public void OnDash(InputValue value)
    {
        if (value.isPressed)
        {
            TryDash();
        }
    }

    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        TryDash();
    }

    private void TryDash()
    {
        if (Time.time < nextDashTime)
        {
            return;
        }

        Vector2 moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        Vector3 dashDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        if (dashDirection.sqrMagnitude <= 0.001f)
        {
            dashDirection = lastMoveDirection;
        }
        else
        {
            dashDirection.Normalize();
        }

        nextDashTime = Time.time + dashCooldown;

        if (rb != null)
        {
            rb.MovePosition(rb.position + dashDirection * dashDistance);
        }
        else
        {
            transform.Translate(dashDirection * dashDistance, Space.World);
        }
    }
}