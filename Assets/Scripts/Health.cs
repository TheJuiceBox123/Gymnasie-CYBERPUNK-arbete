using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHP;
    private int currentHP;

    private Rigidbody2D rb;

    private void Awake()
    {
        // starta med fullt hp
        currentHP = maxHP;
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetMaxHP(int newMax)
    {
        maxHP = newMax;
        currentHP = maxHP;
    }

    public void TakeDamage(int amount, Vector3 sourcePosition, float knockbackForce)
    {
        Vector2 direction = ((Vector2)transform.position - (Vector2)sourcePosition).normalized;
        TakeHit(amount, direction, knockbackForce);
    }

    public void TakeHit(int amount, Vector2 knockbackDirection, float knockbackForce)
    {
        Debug.Log("TakeDamage on " + gameObject.name, this);

        currentHP -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage. HP: {currentHP}/{maxHP}");

        ApplyKnockback(knockbackDirection, knockbackForce);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void ApplyKnockback(Vector2 direction, float force)
    {
        if (rb == null)
        {
            Debug.Log($"{gameObject.name} has no Rigidbody2D - knockback skipped");
            return;
        }

        Debug.Log("Applying knockback");

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);

        // Disable the player's movement shortly
        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.SetKnockedBack(0.2f);
        }

        RangedGroundEnemy rangedGroundEnemy = GetComponent<RangedGroundEnemy>();
        if (rangedGroundEnemy != null)
        {
            rangedGroundEnemy.SetKnockedBack(0.2f);
        }
    }

    void Die()
    {
        Debug.Log("{gameObject.name} died");
        Destroy(gameObject);
    }

}
