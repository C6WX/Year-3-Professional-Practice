using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBarForeground;

    public void UpdateHealthBar(Health health)
    {
        healthBarForeground.fillAmount = health.RemainingHealthPercent();
    }
}