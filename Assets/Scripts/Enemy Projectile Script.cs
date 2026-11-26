using UnityEngine;

public class EnemyProjectileScript : MonoBehaviour
{
    private Vector2 direction;
    private float speed;

    public float lifetime;

    public int damage;
    public float knockbackForce;

    private bool reflected = false; // true when the player parries this projectile

    public void SetDirection(Vector2 direction, float speed)
    {
        this.direction = direction;
        this.speed = speed;
        // Rotate the sprite toward its travel direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Space.World gör att rörelsen är baserad på världen
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
            return;
        }

        if (!reflected && other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            Debug.Log($"Projectile hit player. Found script: {player != null}, parrying: {(player != null && player.IsParrying)}");

            if (player != null && player.IsParrying)
            {
                Reflect();
                player.OnParrySuccess(transform.position);
                return; // no dmg taken
            }

            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage, transform.position, knockbackForce);
            }
            Destroy(gameObject);
        }

        else if (reflected && other.CompareTag("Enemy"))
        {
            Health enemyHealth = other.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage, transform.position, knockbackForce);
            }
            Destroy(gameObject);
        }
    }

    void Reflect()
    {
        reflected = true;
        direction = -direction;
        speed *= 1.5f;
        damage *= 2;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
