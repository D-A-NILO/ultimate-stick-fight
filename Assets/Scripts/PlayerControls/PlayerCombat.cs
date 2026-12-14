using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Punch Settings")]
    [SerializeField] private float punchDamage = 10f;
    [SerializeField] private float punchDuration = 0.15f;
    [SerializeField] private float punchCooldown = 0.4f;
    [SerializeField] private float punchReach = 0.8f;
    [SerializeField] private float punchKnockback = 5f;
    [SerializeField] private float punchUpwardsKB = 0.3f;

    [Header("References")]
    [SerializeField] private Collider2D attackCollider;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private Transform attackPoint;


    private InputAction attackAction;
    private bool canAttack = true;
    private HashSet<Health> hitTargets = new HashSet<Health>();

    private WeaponData CurrentWeapon => playerInventory != null ? playerInventory.WeaponEquipped : null;

    private float Damage => CurrentWeapon != null ? CurrentWeapon.weaponDamage : punchDamage;
    private float AttackSpeed => CurrentWeapon != null ? CurrentWeapon.weaponAttackSpeed : punchCooldown;
    private float Reach => CurrentWeapon != null ? CurrentWeapon.weaponReach : punchReach;
    private float Knockback => CurrentWeapon != null ? CurrentWeapon.knockback : punchKnockback;
    private float UpwardsKnockback => CurrentWeapon != null ? CurrentWeapon.upwardsKnockback : punchUpwardsKB;

    private void Awake()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed && canAttack)
        {
            StartCoroutine(Attack());
        }
    }


    private IEnumerator Attack()
    {
        canAttack = false;
        hitTargets.Clear();

        attackPoint.localPosition = attackPoint.localPosition.normalized * Reach;

        attackCollider.enabled = true;

        yield return new WaitForSeconds(punchDuration);

        attackCollider.enabled = false;

        yield return new WaitForSeconds(
            Mathf.Max(0f, punchCooldown - punchDuration)
        );

        canAttack = true;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!attackCollider.enabled)
            return;

        Health target = other.GetComponentInParent<Health>();

        if (target == null || hitTargets.Contains(target))
            return;

        if (target.transform == transform)
            return;

        hitTargets.Add(target);

        Vector2 attackerPosition = transform.position;
        Vector2 targetPosition = target.transform.position;

        float direction = Mathf.Sign(targetPosition.x - attackerPosition.x);

        // Prevent zero horizontal direction
        if (direction == 0)
            direction = 1f;

        Vector2 knockbackDirection = new Vector2(
            direction,
            UpwardsKnockback
        ).normalized;

        Vector2 knockback = knockbackDirection * Knockback;

        PlayerBlock targetBlock = target.GetComponent<PlayerBlock>();

        if (targetBlock != null)
        {
            targetBlock.TakeHit(Damage, gameObject, knockback);
        }
        else
        {
            target.TakeDamage(Damage, knockback);
        }
    }
}
