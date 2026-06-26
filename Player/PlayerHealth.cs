using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Stats")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private HealthBar healthBar;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float hurtDuration = 0.5f;

    public bool IsHurting { get; private set; } // The Lock for other scripts
    private Rigidbody2D rb;

    private int currentHealth;

    private Animator anim;
    private bool isDead = false;

    private void Start()
    {
        if (healthBar != null) healthBar.SetMaxHealth(maxHealth);
    }

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage, Transform enemyTransform)
    {
        if (isDead || IsHurting) return;

        currentHealth -= damage;
        Debug.Log("Player hit! Current HP: " + currentHealth);
        if (healthBar != null) healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (anim != null) anim.SetTrigger("hurt");
            StartCoroutine(KnockbackRoutine(enemyTransform));
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || IsHurting) return;

        currentHealth -= damage;
        Debug.Log("Player hit! Current HP: " + currentHealth);
        if (healthBar != null) healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (anim != null) anim.SetTrigger("hurt");
        }
    }

    public void Die()
    {
        isDead = true;
        Debug.Log("Player Died!");

        // Disable movement and combat scripts so you can't walk while dead
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerCombat>().enabled = false;
        GetComponent<Rigidbody2D>().velocity = Vector2.zero; // Stop sliding
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        gameObject.layer = LayerMask.NameToLayer("Default");
        GetComponent<CapsuleCollider2D>().enabled = false;

        if (anim != null) anim.SetTrigger("die"); // You need a 'die' trigger later

        gameObject.layer = 0;
        if (GameManager.instance != null)
        { 
            GameManager.instance.LoseLife();
        }
        else
        {
            Debug.LogWarning("GameManager instance is missing! Restarting scene manually for testing.");
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

    }

    private System.Collections.IEnumerator KnockbackRoutine(Transform enemyTransform)
    {
        IsHurting = true;
        if (anim != null) anim.SetTrigger("hurt");

        // 1. Just find out if the enemy is to our left or right.
        // Returns 1 (enemy is left, push right) or -1 (enemy is right, push left)
        float pushDirection = transform.position.x > enemyTransform.position.x ? 1f : -1f;

        rb.velocity = Vector2.zero;

        // 2. Apply a hard-coded arc (e.g., 1 on X, 0.5 on Y) multiplied by force
        rb.AddForce(new Vector2(pushDirection, 0.5f) * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(hurtDuration);

        IsHurting = false;
    }
}