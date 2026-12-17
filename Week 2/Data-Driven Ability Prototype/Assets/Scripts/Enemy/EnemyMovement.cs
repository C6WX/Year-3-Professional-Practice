using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float enemyMovementSpeed = 3f;
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float separationRadius = 2.5f;
    [SerializeField] private float separationStrength = 3f;

    private Rigidbody _rb;
    private PlayerAwarenessController _playerAwarenessController;
    private Vector3 _targetDirection;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();

        if (_rb != null)
        {
            _rb.constraints = RigidbodyConstraints.FreezeRotationX |
                              RigidbodyConstraints.FreezeRotationY |
                              RigidbodyConstraints.FreezeRotationZ;
        }
    }

    private void FixedUpdate()
    {
        UpdateTargetDirection();
        RotateTowardsPlayer();
        SetVelocity();
    }

    private void UpdateTargetDirection()
    {
        if (_playerAwarenessController != null && _playerAwarenessController.AwareOfPlayer)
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
        Vector3 separation = GetSeparationPush();
        Vector3 moveVelocity = _targetDirection * enemyMovementSpeed;

        Vector3 finalVelocity = moveVelocity + separation;

        Vector3 flatVelocity = new Vector3(finalVelocity.x, 0f, finalVelocity.z);
        if (flatVelocity.magnitude > enemyMovementSpeed * 1.25f)
        {
            flatVelocity = flatVelocity.normalized * (enemyMovementSpeed * 1.25f);
        }

        _rb.linearVelocity = new Vector3(flatVelocity.x, _rb.linearVelocity.y, flatVelocity.z);
    }

    private Vector3 GetSeparationPush()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, separationRadius);
        Vector3 push = Vector3.zero;
        int neighbors = 0;

        foreach (Collider col in nearby)
        {
            if (col.gameObject == gameObject) continue;

            EnemyMovement otherEnemy = col.GetComponentInParent<EnemyMovement>();
            if (otherEnemy != null && otherEnemy != this)
            {
                Vector3 away = transform.position - otherEnemy.transform.position;
                away.y = 0f;

                float dist = away.magnitude;
                if (dist < 0.001f)
                {
                    away = (GetEntityId().CompareTo(otherEnemy.GetEntityId()) > 0) ? Vector3.right : Vector3.left;
                    dist = 0.01f;
                }

                if (dist < separationRadius)
                {
                    push += away.normalized * ((separationRadius - dist) / separationRadius);
                    neighbors++;
                }
            }
        }

        if (neighbors > 0)
        {
            push = (push / neighbors) * separationStrength;
        }

        return push;
    }
}