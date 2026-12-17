using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldowns : MonoBehaviour
{
    [SerializeField] private Image gunForeground;
    [SerializeField] private Shoot shoot;

    [SerializeField] private Image swordForeground;
    [SerializeField] private Sword sword;

    [SerializeField] private Image dashForeground;
    [SerializeField] private Player player;

    private void Awake()
    {
        if (shoot == null)
        {
            shoot = FindAnyObjectByType<Shoot>();
        }

        if (sword == null)
        {
            sword = FindAnyObjectByType<Sword>();
        }

        if (player == null)
        {
            player = FindAnyObjectByType<Player>();
        }
    }

    private void Update()
    {
        if (gunForeground != null && shoot != null)
        {
            gunForeground.fillAmount = shoot.RemainingCooldown();
        }

        if (swordForeground != null && sword != null)
        {
            swordForeground.fillAmount = sword.RemainingSwordCooldown();
        }

        if (dashForeground != null && player != null)
        {
            dashForeground.fillAmount = player.RemainingDashCooldown();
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

    public void UpdateSwordUI(Sword targetSword)
    {
        Sword activeSword = targetSword != null ? targetSword : sword;
        if (swordForeground != null && activeSword != null)
        {
            swordForeground.fillAmount = activeSword.RemainingSwordCooldown();
        }
    }

    public void UpdateDashUI(Player targetPlayer)
    {
        Player activePlayer = targetPlayer != null ? targetPlayer : player;
        if (dashForeground != null && activePlayer != null)
        {
            dashForeground.fillAmount = activePlayer.RemainingDashCooldown();
        }
    }
}