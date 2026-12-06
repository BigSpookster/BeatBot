
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private float damage = 1f;
    [SerializeField] private bool ignoreAttckImmunity = false;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCombat playerCombat = other.GetComponentInParent<PlayerCombat>();

            // Prevent enemy contact damage while the player is attacking.
            if (!ignoreAttckImmunity && playerCombat != null && playerCombat.IsAttacking)
                return;

            PlayerStats playerStats = other.GetComponentInParent<PlayerStats>();

            if (playerStats != null)
            {
                playerStats.TakeDamage(damage);
            }
        }
    }
}
