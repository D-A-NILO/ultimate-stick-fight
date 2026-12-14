using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBlock : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private GameObject blockSprite;

    [Header("Defense Settings")]
    [SerializeField] private float parryDuration = 0.2f;
    [SerializeField] private float blockDamageMultiplier = 0.25f;
    [SerializeField] private float parryStunDuration = 0.5f;

    private bool isBlocking;
    private float parryEndTime;

    public bool IsBlocking => isBlocking;

    private bool IsParrying => isBlocking && Time.time < parryEndTime;

    public void Block(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isBlocking = true;
            blockSprite.SetActive(true);
            parryEndTime = Time.time + parryDuration;
        }

        if (context.canceled)
        {
            isBlocking = false;
            blockSprite.SetActive(false);
        }
    }

    public void TakeHit(float damage, GameObject attacker, Vector2 knockback)
    {
        if (isBlocking && IsFacing(attacker))
        {
            if (IsParrying)
            {
                PlayerCombat attackerCombat = attacker.GetComponent<PlayerCombat>();
                if (attackerCombat != null)
                {
                    attackerCombat.Stun(parryStunDuration);
                }

                return;
            }

            damage *= blockDamageMultiplier;
            knockback *= blockDamageMultiplier;
        }

        playerHealth.TakeDamage(damage, knockback);
    }

    private bool IsFacing(GameObject attacker)
    {
        Vector2 aim = attackPoint.position - transform.position;
        Vector2 toAttacker = attacker.transform.position - transform.position;
        return Vector2.Dot(aim, toAttacker) > 0f;
    }
}