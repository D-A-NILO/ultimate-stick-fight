using UnityEngine;
using UnityEngine.InputSystem.Utilities;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float knockbackDuration = 0.25f;

    private float currentHealth;
    private Rigidbody2D rb;

    private PlayerMovement playerMovement;

    private void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void TakeDamage(float damage, Vector2 knockback)
    {
        currentHealth -= damage;



        // Apply knockback
        if (rb != null)
        {
            rb.AddForce(
                knockback * knockbackForce,
                ForceMode2D.Impulse
            );

            if (playerMovement != null)
            {
                playerMovement.StartKnockback(knockbackDuration);
            }
        }
        else
        {
            Debug.LogError("Enemy Rigidbody2D not found!");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " died!");

        Destroy(gameObject);
    }
}
