using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class Sword : MonoBehaviour
{
    [Header("Attack Values")]
    [SerializeField] private float attackDistance = 3.5f;
    [SerializeField] private float attackRadius = 0.9f;
    [SerializeField] private float closeFrontBackstep = 0.75f;
    [SerializeField] [Range(-1f, 1f)] private float minFrontDot = 0.2f;
    [SerializeField] private float attackDelay = 0.05f;
    [SerializeField] private float cooldownDuration = 0.8f;
    [SerializeField] private int attackDamage = 100;
    [SerializeField] private LayerMask attackLayer = ~0;
    [SerializeField] private float rayHeightOffset = 0.5f;
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private float hitEffectLifetime = 2f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip swordSound;
    [SerializeField] [Range(0f, 1f)] private float swordVolume = 1f;

    private float _cooldownTimer;
    private float _attackDelayTimer;
    private bool _waitingForAttackDelay;

    public float RemainingSwordCooldown()
    {
        if (cooldownDuration <= 0f)
        {
            return 0f;
        }

        return Mathf.Clamp01(_cooldownTimer / cooldownDuration);
    }

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (_waitingForAttackDelay)
        {
            _attackDelayTimer -= Time.deltaTime;
            if (_attackDelayTimer <= 0f)
            {
                _waitingForAttackDelay = false;
                AttackRaycast();
            }
        }

        if (_cooldownTimer > 0f)
        {
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
        }
    }

    private void OnSword(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Attack();
        }
    }

    private void Attack()
    {
        if (_cooldownTimer > 0f)
        {
            return;
        }

        _cooldownTimer = cooldownDuration;
        PlaySwordSound();

        if (attackDelay <= 0f)
        {
            _waitingForAttackDelay = false;
            AttackRaycast();
            return;
        }

        if (!_waitingForAttackDelay)
        {
            _attackDelayTimer = attackDelay;
            _waitingForAttackDelay = true;
        }
    }

    private void PlaySwordSound()
    {
        if (audioSource == null || swordSound == null)
        {
            return;
        }

        audioSource.PlayOneShot(swordSound, swordVolume);
    }

    private void AttackRaycast()
    {
        Vector3 origin = transform.position + Vector3.up * rayHeightOffset;
        Vector3 direction = transform.forward;
        Vector3 flatForward = new Vector3(direction.x, 0f, direction.z);
        if (flatForward.sqrMagnitude > 0.0001f)
        {
            flatForward.Normalize();
        }

        float backstep = Mathf.Max(0f, closeFrontBackstep);
        Vector3 castOrigin = origin - direction * backstep;
        float castDistance = attackDistance + backstep;
        Vector3 fallbackPoint = origin + direction * Mathf.Min(attackDistance, 1.5f);

        Debug.DrawRay(origin, direction * attackDistance, Color.red, 0.5f);

        RaycastHit[] hits = Physics.SphereCastAll(
            castOrigin,
            attackRadius,
            direction,
            castDistance,
            attackLayer,
            QueryTriggerInteraction.Collide
        );

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        bool damagedTarget = false;
        Vector3 effectPoint = fallbackPoint;
        Vector3 effectNormal = -direction;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null || hit.collider.transform.root == transform.root)
            {
                continue;
            }

            Vector3 checkPoint = hit.point == Vector3.zero ? hit.collider.ClosestPoint(origin) : hit.point;
            Vector3 toTarget = checkPoint - origin;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude > 0.001f && flatForward.sqrMagnitude > 0.0001f)
            {
                if (Vector3.Dot(flatForward, toTarget.normalized) < minFrontDot)
                {
                    continue;
                }
            }

            Health targetHealth = FindHealth(hit.collider);
            if (targetHealth != null)
            {
                effectPoint = hit.point == Vector3.zero ? checkPoint : hit.point;
                effectNormal = hit.normal.sqrMagnitude > 0.001f ? hit.normal : -direction;
                targetHealth.TakeDamage(attackDamage);
                damagedTarget = true;
                break;
            }
        }

        SpawnHitEffect(effectPoint, effectNormal, damagedTarget);
    }

    private Health FindHealth(Collider col)
    {
        return col.GetComponent<Health>()
               ?? col.GetComponentInParent<Health>()
               ?? col.transform.root.GetComponentInChildren<Health>();
    }

    private void SpawnHitEffect(Vector3 effectPoint, Vector3 effectNormal, bool hitEnemy)
    {
        if (hitEffect == null)
        {
            return;
        }

        Quaternion spawnRotation = hitEnemy
            ? Quaternion.LookRotation(effectNormal)
            : Quaternion.LookRotation(transform.forward);

        GameObject spawnedEffect = Instantiate(hitEffect, effectPoint, spawnRotation);
        if (hitEffectLifetime > 0f)
        {
            Destroy(spawnedEffect, hitEffectLifetime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position + Vector3.up * rayHeightOffset;
        Vector3 direction = transform.forward;
        Vector3 castOrigin = origin - direction * Mathf.Max(0f, closeFrontBackstep);
        Vector3 end = origin + direction * attackDistance;

        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.35f);
        Gizmos.DrawWireSphere(castOrigin, attackRadius);
        Gizmos.DrawWireSphere(end, attackRadius);
        Gizmos.DrawLine(castOrigin, end);
    }
}