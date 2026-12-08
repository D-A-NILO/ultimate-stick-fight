using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private Transform playerHand;
    public WeaponData heldWeapon;
    private GameObject equippedWeapon;

    public WeaponData WeaponEquipped { get; private set; }

    public bool HasWeapon()
    { 
        return heldWeapon != null;
    }

    public void AddWeapon(WeaponData weapon)
    {
        if (weapon == null || HasWeapon())
            return;

        heldWeapon = weapon;
        WeaponEquipped = weapon;

        EquipWeapon(weapon);

        Debug.Log($"{weapon.weaponName} was picked up");
    }

    public void RemoveWeapon()
    {
        if (!HasWeapon())
            return;

        Debug.Log($"{heldWeapon.weaponName} was removed");

        heldWeapon = null;
        WeaponEquipped = null;

        if (equippedWeapon != null)
        {
            Destroy(equippedWeapon);
            equippedWeapon = null;
        }
    }

    public void EquipWeapon(WeaponData weaponData)
    {
        if (weaponData == null)
            return;

        if (equippedWeapon != null)
            Destroy(equippedWeapon);

        equippedWeapon = Instantiate(weaponData.weaponPrefab,playerHand);

        equippedWeapon.transform.localPosition = Vector3.zero;
        equippedWeapon.transform.localRotation = Quaternion.identity;
    }
}