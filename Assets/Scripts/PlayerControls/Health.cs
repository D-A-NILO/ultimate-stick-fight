using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float knockbackDuration = 0.25f;
    [SerializeField] private float invincibleTime = 0.5f;

    private float currentHealth;
    private float invincibleUntil;
    private Rigidbody2D rb;
    private PlayerMovement playerMovement;

    public event Action<Health> Died;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        ResetHealth();
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        invincibleUntil = 0f;
    }

    public void TakeDamage(float damage, Vector2 knockback)
    {
        if (currentHealth <= 0f || Time.time < invincibleUntil)
        {
            return;
        }

        currentHealth -= damage;
        invincibleUntil = Time.time + invincibleTime;
        Debug.Log($"{name} took {damage} damage, {currentHealth} left");

        rb.AddForce(knockback, ForceMode2D.Impulse);
        playerMovement.StartKnockback(knockbackDuration);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"{name} died");
        Died?.Invoke(this);

        gameObject.SetActive(false);
    }
}