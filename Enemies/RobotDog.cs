using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotDog : MeleeEnemy
{

    protected override void Awake()
    {
        base.Awake();

        maxHealth = 3;
        damagePower = 1;
        attackCooldown = 1.5f;
        visionRange = 1.5f;
        movementSpeed = 3f;
    }
    void Update()
    {
        if (SeesPlayer())
        {
            rb.velocity = Vector2.zero;
            Attack();
        }
        else
        {
            Patrol();
        }
    }
}