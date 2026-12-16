using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int health = 100;
    [SerializeField] private int maxHealth = 100;

    [Header("Events")]
    public UnityEvent OnDeath;
    public UnityEvent OnDamaged;
    public UnityEvent OnHealthChanged;

    [Header("Camera")]
    public CameraShake cameraShake;

    private bool isPlayer;
    public bool isInvincible { get; set; }

    private void Awake()
    {
        isPlayer = TryGetComponent<Player>(out _);
    }
    
    public float RemainingHealthPercent()
    {
        return (float)health / (float)maxHealth;
    }
    
    public void TakeDamage(int damage)
    {
        // If health is 0 or invincible, do nothing
        if (health == 0 || isInvincible)
        {
            return;
        }

        health -= damage;

        // If the player is the one taking damage, trigger camera shake
        if (isPlayer && cameraShake != null)
        {
            cameraShake.StartShake(0.15f, 0.25f);
        }
        
        OnHealthChanged.Invoke();

        Debug.Log("Damage Taken! Health = " + health);

        // If health is less than 0, set it back to 0
        if (health < 0)
        {
            health = 0;
        }

        if (health == 0)
        {
            OnDeath.Invoke();
        }
        else
        {
            OnDamaged.Invoke();
        }
    }
}