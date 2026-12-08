using UnityEngine;

public class ThrownWeapon : MonoBehaviour
{
    private enum WeaponState
    {
        Flying,
        Dropped
    }

    [Header("Pickup Settings")]
    [SerializeField] private float ownerPickupDelay = 0.5f;

    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private Collider2D weaponCollider;

    private WeaponData weaponData;
    private GameObject owner;

    private WeaponState currentState;

    private float pickupTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        weaponCollider = GetComponent<Collider2D>();

        currentState = WeaponState.Flying;
    }

    public void Initialize(
        WeaponData data,
        GameObject weaponOwner,
        Vector2 direction)
    {
        weaponData = data;
        owner = weaponOwner;

        currentState = WeaponState.Flying;

        pickupTime = Time.time + ownerPickupDelay;

        rb.gravityScale = 0f;
        rb.linearVelocity = direction.normalized * weaponData.throwSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Pit detection
        if (other.CompareTag("Pit"))
        {
            Destroy(gameObject);
            return;
        }

 

        // Only detect players while flying
        if (currentState == WeaponState.Flying)
        {
            Health target = other.GetComponentInParent<Health>();

            if (target != null)
            {
                // Don't hit the player who threw the weapon
                if (target.gameObject == owner)
                    return;

                HitPlayer(target, other);
                return;
            }
        }

        // Pickup detection
        if (currentState == WeaponState.Dropped)
        {
            PlayerInventory inventory =
                other.GetComponentInParent<PlayerInventory>();

            if (inventory == null)
                return;

            // Prevent the original thrower from picking it up immediately
            if (inventory.gameObject == owner && Time.time < pickupTime)
                return;

            if (inventory.HasWeapon())
                return;

            inventory.AddWeapon(weaponData);

            Destroy(gameObject);
        }
    }

    private void HitPlayer(Health target, Collider2D other)
    {
        Vector2 knockbackDirection = new Vector2(
            Mathf.Sign(target.transform.position.x - owner.transform.position.x),
            weaponData.upwardsKnockback
        ).normalized;

        Vector2 knockback =
            knockbackDirection * weaponData.knockback;

        PlayerBlock targetBlock =
            target.GetComponent<PlayerBlock>();

        if (targetBlock != null)
        {
            targetBlock.TakeHit(
                weaponData.weaponDamage,
                owner,
                knockback
            );
        }
        else
        {
            target.TakeDamage(
                weaponData.weaponDamage,
                knockback
            );
        }

        DropWeapon();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentState != WeaponState.Flying)
            return;

        int layer = collision.gameObject.layer;

        if ((groundLayer.value & (1 << layer)) != 0)
        {
            DropWeapon();
        }
    }

    private void DropWeapon()
    {
        currentState = WeaponState.Dropped;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        rb.bodyType = RigidbodyType2D.Kinematic;

        // Allow the weapon to be picked up
        weaponCollider.isTrigger = true;
    }
}
