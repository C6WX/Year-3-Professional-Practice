using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float enemyMovementSpeed = 3f;
    [SerializeField] private float rotationSpeed = 360f;

    private Rigidbody _rb;
    private PlayerAwarenessController _playerAwarenessController;
    private Vector3 _targetDirection;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();
    }

    private void FixedUpdate()
    {
        UpdateTargetDirection();
        RotateTowardsPlayer();
        SetVelocity();
    }

    private void UpdateTargetDirection()
    {
        if (_playerAwarenessController.AwareOfPlayer)
        {
            Vector2 dir = _playerAwarenessController.DirectionToPlayer;
            _targetDirection = new Vector3(dir.x, 0f, dir.y).normalized;
        }
        else
        {
            _targetDirection = Vector3.zero;
        }
    }

    private void RotateTowardsPlayer()
    {
        if (_targetDirection == Vector3.zero)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(_targetDirection, Vector3.up);
        Quaternion rotation = Quaternion.RotateTowards(_rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        _rb.MoveRotation(rotation);
    }

    private void SetVelocity()
    {
        if (_targetDirection == Vector3.zero)
        {
            _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
        }
        else
        {
            Vector3 moveVelocity = transform.forward * enemyMovementSpeed;
            _rb.linearVelocity = new Vector3(moveVelocity.x, _rb.linearVelocity.y, moveVelocity.z);
        }
    }
}