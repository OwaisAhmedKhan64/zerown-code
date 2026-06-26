using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MeleeEnemy : Enemy
{
    [SerializeField] Transform attackingPoint;

    protected override void Attack()
    {
        if (Time.time <= nextAttackTime || isAttacking) return;

        if (anim != null)
        {
            anim.SetTrigger("melee");
        }

        StartCoroutine(MeleeRoutine());
        nextAttackTime = Time.time + attackCooldown;
    }

    protected IEnumerator MeleeRoutine()
    {
        isAttacking = true;
        CheckMeleeHit();
        yield return new WaitForSeconds(0.67f);
        isAttacking = false;
    }

    protected void CheckMeleeHit()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackingPoint.position, visionRange, targetLayer);

        if (hit != null)
        {
            PlayerHealth health = hit.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damagePower, transform);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackingPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackingPoint.position, visionRange);
        }
    }
}