using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldowns : MonoBehaviour
{
    [SerializeField] private Image gunForeground;
    [SerializeField] private Shoot shoot;

    private void Awake()
    {
        if (shoot == null)
        {
            shoot = FindAnyObjectByType<Shoot>();
        }
    }

    private void Update()
    {
        if (gunForeground != null && shoot != null)
        {
            gunForeground.fillAmount = shoot.RemainingCooldown();
        }
    }

    public void UpdateShootUI(Shoot targetShoot)
    {
        Shoot activeShoot = targetShoot != null ? targetShoot : shoot;
        if (gunForeground != null && activeShoot != null)
        {
            gunForeground.fillAmount = activeShoot.RemainingCooldown();
        }
    }
    
    [SerializeField] private Image swordForeground;
    
}