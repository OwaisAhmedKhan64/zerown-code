using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HRobotShooter : ShooterEnemy
{
    protected override void Awake()
    {
        base.Awake();

        maxHealth = 10;
        damagePower = 1;
        attackCooldown = 0.25f;
        visionRange = 6f;
        movementSpeed = 2f;

    }
    void Update()
    {
        if (isAttacking)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        if (SeesPlayer())
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            Attack();
        }
        else
        {
            Patrol();
        }
    }
}
