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
        WeaponEquipped = weapon;

        if (heldWeapon = null)
        {
            return;
        }

        if (HasWeapon())
        {
            Debug.Log("player already has weapon");
            return;
        }
            
        heldWeapon = weapon;
        Debug.Log($"{weapon.weaponName} was picked up");
    }

    public void RemoveWeapon()
    {
        if (!HasWeapon())
        {
            return;
        }

        Debug.Log($"{heldWeapon.weaponName} was removed");

        heldWeapon = null;
    }

    public void EquipWeapon(WeaponData weaponData)
    {
        if (weaponData == null)
            return;


        if (equippedWeapon != null)
        {
            Destroy(equippedWeapon);
        }


        equippedWeapon = Instantiate(
            weaponData.weaponPrefab,
            playerHand
        );


        equippedWeapon.transform.localPosition = Vector3.zero;
        equippedWeapon.transform.localRotation = Quaternion.identity;
    }

}
