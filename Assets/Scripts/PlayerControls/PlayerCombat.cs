using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Punches (or swings the held weapon) in the direction the player is aiming.
public class PlayerCombat : MonoBehaviour
{
    [Header("Punch")]
    [SerializeField] private float punchDamage = 10f;
    [SerializeField] private float punchCooldown = 0.4f;
    [SerializeField] private float punchReach = 0.8f;
    [SerializeField] private float punchKnockback = 5f;
    [SerializeField] private float punchUpwardsKB = 0.3f;
    [SerializeField] private float hitRadius = 0.4f;

    [Header("References")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerBlock playerBlock;

    private Health myHealth;
    private PlayerMovement playerMovement;
    private float nextAttackTime;
    private float stunnedUntil;

    private WeaponData CurrentWeapon => playerInventory.WeaponEquipped;

    private float Damage => CurrentWeapon != null ? CurrentWeapon.weaponDamage : punchDamage;
    private float Reach => CurrentWeapon != null ? CurrentWeapon.weaponReach : punchReach;
    private float Knockback => CurrentWeapon != null ? CurrentWeapon.knockback : punchKnockback;
    private float UpwardsKnockback => CurrentWeapon != null ? CurrentWeapon.upwardsKnockback : punchUpwardsKB;

    private Vector2 HitCenter
    {
        get
        {
            Vector2 aimDirection = (attackPoint.position - transform.position).normalized;
            return (Vector2)transform.position + aimDirection * Reach;
        }
    }

    private void Awake()
    {
        myHealth = GetComponent<Health>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        if (Time.time < nextAttackTime || Time.time < stunnedUntil || playerBlock.IsBlocking)
        {
            return;
        }

        nextAttackTime = Time.time + punchCooldown;
        HitEveryoneInReach();
    }

    public void Stun(float duration)
    {
        stunnedUntil = Time.time + duration;
        playerMovement.StartKnockback(duration);
    }

    private void HitEveryoneInReach()
    {
        List<Health> alreadyHit = new List<Health>();

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(HitCenter, hitRadius))
        {
          
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target == myHealth || alreadyHit.Contains(target))
            {
                continue;
            }

            alreadyHit.Add(target);

            float side = Mathf.Sign(target.transform.position.x - transform.position.x);
            Vector2 knockback = new Vector2(side, UpwardsKnockback).normalized * Knockback;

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

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(HitCenter, hitRadius);
    }
}