using UnityEngine;

public class Gun : Weapon
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    public override void Attack()
    {
        if (!CanAttack()) return;

        FireBullet();

        nextAttackTime = Time.time + cooldown;

        UpdateAnimations();
    }

    private void FireBullet()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Bullet.Create(bulletPrefab, firePoint, transform.localScale.x, damage);
        }
    }

    private void UpdateAnimations()
    {
        if (anim == null) return;

        anim.SetTrigger("shoot");
    }
}