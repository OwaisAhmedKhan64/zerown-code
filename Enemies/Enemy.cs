using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : MonoBehaviour, IDamageable
{
    protected Rigidbody2D rb;
    protected Animator anim;

    [Header("Layers")]
    [SerializeField] protected LayerMask targetLayer;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected bool facesLeftByDefault = true;

    [Header("Health Stats")]
    [SerializeField] protected int maxHealth = 3;
    protected int currentHealth;

    [Header("Combat Stats")]
    [SerializeField] protected int damagePower = 1;
    [SerializeField] protected float attackCooldown = 1.5f;
    [SerializeField] protected float visionRange = 1.5f;
    [SerializeField] protected float attackDelay = 0.5f;
    protected float nextAttackTime;
    protected bool isAttacking;

    [Header("Movement Stats")]
    [SerializeField] protected float movementSpeed = 5f;
    [SerializeField] protected Transform edgeCheck;
    protected bool isMovingLeft = true;
    protected float lastFlipTime;

    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;
        isMovingLeft = facesLeftByDefault;
    }

    public virtual void TakeDamage(int damageTaken) 
    {
        currentHealth -= damageTaken;

        if (anim != null)
        {
            anim.SetTrigger("hurt");
        }

        if (currentHealth <= 0)
        {
            Die();
        }

        StopAllCoroutines();
        isAttacking = false;

    }

    public virtual void Die()
    {
        this.enabled = false;

        rb.velocity = new Vector2(0, rb.velocity.y);

        if (anim != null)
        {
            anim.SetTrigger("die");
        }
        Destroy(gameObject, 0.5f);
    }

    protected virtual void Patrol()
    {
        int moveDir = isMovingLeft ? -1 : 1;

        rb.velocity = new Vector2(moveDir * movementSpeed, rb.velocity.y);

        if (Time.time >= lastFlipTime + 0.2f)
        {
            bool doesHitWall = Physics2D.Raycast(edgeCheck.position, Vector2.right * moveDir, 0.5f, groundLayer);
            bool isNearEdge = !Physics2D.Raycast(edgeCheck.position, Vector2.down, 1f, groundLayer);

            if (doesHitWall || isNearEdge)
            {
                Flip();
            }
        }
    }

    protected void Flip()
    {
        isMovingLeft = !isMovingLeft;
        transform.localScale = new Vector3(facesLeftByDefault ? (isMovingLeft ? 1 : -1) : (isMovingLeft ? -1 : 1), 1, 1);
        lastFlipTime = Time.time;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            float myX = transform.position.x;
            float otherX = collision.transform.position.x;

            bool hitFromFront = (!isMovingLeft && otherX > myX) || (isMovingLeft && otherX < myX);

            if (hitFromFront)
            {
                Flip();
            }
        }
    }

    protected bool SeesPlayer()
    {
        float moveDir = isMovingLeft ? -1 : 1;
        RaycastHit2D rayHit = Physics2D.Raycast(transform.position, Vector2.right * moveDir, visionRange, targetLayer);
        Debug.DrawRay(transform.position, Vector2.right * moveDir * visionRange, Color.yellow);
        return rayHit.collider != null;
    }
    protected abstract void Attack();
}