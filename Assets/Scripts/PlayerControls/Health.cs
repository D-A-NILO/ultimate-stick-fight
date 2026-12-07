using UnityEngine;
using UnityEngine.InputSystem.Utilities;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 5f;

    private float currentHealth;
    private Rigidbody2D rb;

    private void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(float damage, Vector2 knockback)
    {
        currentHealth -= damage;

        Debug.Log(gameObject.name + " took " + damage + " damage!");

        // Apply knockback
        if (rb != null)
        {
            rb.AddForce(knockback * knockbackForce,ForceMode2D.Impulse);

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
