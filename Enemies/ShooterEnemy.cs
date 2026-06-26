using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ShooterEnemy : Enemy
{
    [Header("Shooting Stats")]
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected GameObject projectilePrefab;

    protected override void Attack()
    {
        if (Time.time < nextAttackTime || isAttacking) return;

        isAttacking = true;

        if (anim != null)
        {
            anim.SetTrigger("shoot");
        }

        StartCoroutine(ShootRoutine());

        nextAttackTime = Time.time + attackCooldown;
    }

    private IEnumerator ShootRoutine()
    {
        
        Debug.Log("1. ShootRoutine Started!");

        yield return new WaitForSeconds(attackDelay);

        if (projectilePrefab != null && firePoint != null)
        {
            Debug.Log("2. Instantiate is running!");
            GameObject bulletObj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Bullet bulletScript = bulletObj.GetComponent<Bullet>();

            if (bulletScript != null)
            {
                // Find the player again to get a fresh target position
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    // Calculate the vector from the gun tip to the player
                    Vector3 playerDir = player.transform.position;
                    playerDir.y += 1.5f;
                    Vector2 targetDir = (playerDir - firePoint.position).normalized;
                    bulletScript.SetupDirect(targetDir, damagePower,transform);
                }
            }
        }
        else
        {
            Debug.LogError("3. Prefab or firePoint is MISSING in Inspector!");
        }

        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }
}
