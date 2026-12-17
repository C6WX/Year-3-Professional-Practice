using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class Shoot : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float fireCooldown = 2f;
    [SerializeField] private float maxFireCooldown = 2f;
    [SerializeField] private float spawnDistance = 0.2f;

    private float cooldownTimer;
    private Collider[] _playerColliders;

    [Header("Events")]
    public UnityEvent OnShoot;

    public float RemainingCooldown()
    {
        float totalCooldown = maxFireCooldown > 0f ? maxFireCooldown : fireCooldown;
        if (totalCooldown <= 0f)
        {
            return 0f;
        }

        return Mathf.Clamp01(cooldownTimer / totalCooldown);
    }

    private void Awake()
    {
        _playerColliders = GetComponentsInChildren<Collider>();
    }

    private void OnFire(InputValue inputValue)
    {
        if (inputValue.isPressed && cooldownTimer <= 0f)
        {
            FireBullet();
            cooldownTimer = fireCooldown;
            OnShoot.Invoke();
        }
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);
            OnShoot.Invoke();
        }
    }

    private void FireBullet()
    {
        if (bulletPrefab == null) return;

        Transform origin = muzzlePoint != null ? muzzlePoint : transform;
        Vector3 fireDirection = origin.forward;
        Vector3 spawnPosition = origin.position + fireDirection * spawnDistance;

        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, origin.rotation);

        Collider[] bulletColliders = bullet.GetComponentsInChildren<Collider>();
        foreach (Collider bulletCol in bulletColliders)
        {
            foreach (Collider playerCol in _playerColliders)
            {
                if (bulletCol != null && playerCol != null)
                {
                    Physics.IgnoreCollision(bulletCol, playerCol, true);
                }
            }
        }

        if (bullet.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = fireDirection * bulletSpeed;
        }
    }
}