using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBlock : MonoBehaviour
{
    [SerializeField] private Health playerHealth;

    [Header("Defense Settings")]
    [SerializeField] private float parryDuration = 0.2f;
    [SerializeField] private float blockDamageMultiplier = 0.25f;

    private bool isBlocking;
    private bool isParrying;

    public bool IsBlocking => isBlocking;
    public bool IsParrying => isParrying;

    private float parryTimer;

    private void Update()
    {
        HandleDefense();

        if (isParrying)
        {
            Debug.Log("PARRYING");
        }
        else if (isBlocking)
        {
            Debug.Log("BLOCKING");
        }
    }

    public void Block(InputAction.CallbackContext context)
    {
        // Block button pressed
        if (context.started)
        {
            isBlocking = true;
            isParrying = true;

            parryTimer = parryDuration;
        }

        // Block button released
        if (context.canceled)
        {
            isBlocking = false;
            isParrying = false;
        }
    }

    private void HandleDefense()
    {
        // Parry timer
        if (isParrying)
        {
            parryTimer -= Time.deltaTime;

            if (parryTimer <= 0f)
            {
                isParrying = false;
            }
        }
    }

    public void TakeHit(float damage, GameObject attacker,Vector2 knockback)
    {
        if (isParrying)
        {
            Debug.Log("Successful Parry!");
            return;
        }

        if (isBlocking)
        {
            damage *= blockDamageMultiplier;
            Debug.Log("Blocked attack! Reduced damage.");

            // Optional: reduce knockback while blocking
            knockback *= blockDamageMultiplier;
        }

        playerHealth.TakeDamage(damage, knockback);
    }
}

