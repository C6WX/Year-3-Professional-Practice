using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 0.75f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] [Range(0f, 1f)] private float attackVolume = 1f;

    private float _cooldownTimer;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
        }
    }

    private void OnCollisionStay(Collision other)
    {
        if (_cooldownTimer > 0f)
        {
            return;
        }

        if (!other.gameObject.CompareTag("Player"))
        {
            return;
        }

        Health health = other.gameObject.GetComponent<Health>()
                        ?? other.gameObject.GetComponentInParent<Health>();

        if (health != null)
        {
            health.TakeDamage(damage);
            PlayAttackSound();
            _cooldownTimer = attackCooldown;
        }
    }

    private void PlayAttackSound()
    {
        if (audioSource == null || attackSound == null)
        {
            return;
        }
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(attackSound, attackVolume);
    }

    public void Death()
    {
        Destroy(gameObject);
    }
}