using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private int health = 100;
    [SerializeField] private int maxHealth = 100;

    public UnityEvent OnDeath; 
    public UnityEvent OnDamaged;
    
    public bool isInvincible { get; set; }
    
    public void TakeDamage(int damage)
    {
        // If health is 0, do nothing
        if (health == 0)
        {
            //Returns from the function to stop damage from being taken
            return;
        }

        if (isInvincible)
        {
            //Returns from the function to stop damage from being taken
            return;
        }
        
        health -= damage;
        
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
