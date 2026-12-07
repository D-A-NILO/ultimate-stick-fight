using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject weaponPrefab;

    public float weaponDamage;
    public float weaponAttackSpeed;
    public float weaponReach;
    public float knockback;
    public float upwardsKnockback;
}
