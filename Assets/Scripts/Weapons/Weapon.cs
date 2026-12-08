using UnityEngine;

public class Weapon : MonoBehaviour
{
    public WeaponData weaponData;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerInventory playerInventory = collision.GetComponent<PlayerInventory>();

        if (playerInventory != null && !playerInventory.HasWeapon())
        { 
            playerInventory.AddWeapon(weaponData);
            playerInventory.EquipWeapon(weaponData);
            Destroy(gameObject);
        }
    }
}
