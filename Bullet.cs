using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifeTime = 2f;
    private int damage = 1;
    private Rigidbody2D rb;
    private Vector3 baseScale;
    private Transform owner;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        baseScale = transform.localScale;
    }

    public void Setup(float direction, int damageValue)
    {
        if (rb == null) return;

        this.damage = damageValue;

        rb.velocity = new Vector2(direction * speed, 0);

        transform.localScale = new Vector3(baseScale.x * direction, baseScale.y, baseScale.z);
    }

    public void SetupRanged(int damageValue)
    {
        this.damage = damageValue;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // transform.right is a built-in Unity vector that points 
            // where the object's X-axis is facing after rotation.
            rb.velocity = transform.right * speed;
        }
    }

    public void SetupDirect(Vector2 direction, int damageValue, Transform shooter)
    {
        this.damage = damageValue;
        this.owner = shooter;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Set the velocity exactly toward the target vector
            rb.velocity = direction * speed;

            // Visual: Rotate the bullet to look at where it is flying
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    public static void Create(GameObject prefab, Transform firePoint, float direction, int damage)
    {
        GameObject obj = Instantiate(prefab, firePoint.position, Quaternion.identity);
        Bullet script = obj.GetComponent<Bullet>();
        script.Setup(direction, damage);
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform == owner) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player != null && gameObject.layer == LayerMask.NameToLayer("Bullet_Enemy"))
        {
            // Call the version with 2 arguments (Damage + Bullet Position)
            player.TakeDamage(damage, transform);
            Destroy(gameObject);
            return;
        }

        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable != null)
        {
            if (other.CompareTag("Player") && gameObject.layer == LayerMask.NameToLayer("Bullet_Enemy"))
            {
                other.GetComponent<PlayerHealth>()?.TakeDamage(damage, transform);
            }
            else
            {
                damageable.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}