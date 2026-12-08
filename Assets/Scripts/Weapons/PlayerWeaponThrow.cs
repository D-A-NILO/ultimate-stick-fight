using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponThrow : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private Transform attackPoint;

    public void Throw(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (!playerInventory.HasWeapon())
            return;

        WeaponData weapon = playerInventory.WeaponEquipped;

        if (weapon == null || weapon.thrownPrefab == null)
            return;

        // Calculate throwing direction
        Vector2 direction = (
            attackPoint.position - transform.position
        ).normalized;

        // Spawn thrown weapon
        GameObject thrownObject = Instantiate(
            weapon.thrownPrefab,
            attackPoint.position,
            attackPoint.rotation
        );

        // Initialize projectile
        ThrownWeapon thrownWeapon =
            thrownObject.GetComponent<ThrownWeapon>();

        if (thrownWeapon != null)
        {
            thrownWeapon.Initialize(
                weapon,
                transform.root.gameObject,
                direction
            );
        }
        else
        {
            Destroy(thrownObject);
            return;
        }

        // Remove weapon from inventory
        playerInventory.RemoveWeapon();
    }
}
