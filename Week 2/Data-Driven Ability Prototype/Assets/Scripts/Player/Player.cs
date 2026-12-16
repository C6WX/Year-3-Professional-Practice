using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float dashDistance = 3f;
    [SerializeField] private float dashCooldown = 1f;

    private float horizontalInput;
    private float verticalInput;
    private float nextDashTime;

    private InputAction moveAction;
    private InputAction dashAction;

    void Start()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        dashAction = playerInput.actions["Jump"];
    }

    void Update()
    {
        //Movement
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        horizontalInput = moveInput.x;
        verticalInput = moveInput.y;

        transform.Translate(Vector3.right * (horizontalInput * moveSpeed * Time.deltaTime));
        transform.Translate(Vector3.forward * (verticalInput * moveSpeed * Time.deltaTime));

        //Dash in movement direction
        if (dashAction.WasPressedThisFrame() && Time.time >= nextDashTime)
        {
            nextDashTime = Time.time + dashCooldown;
            transform.Translate(Vector3.right * (horizontalInput * dashDistance));
            transform.Translate(Vector3.forward * (verticalInput * dashDistance));
        }
    }
}