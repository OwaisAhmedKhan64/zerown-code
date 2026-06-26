using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected string weaponName;
    [SerializeField] protected float cooldown = 0.325f;
    [SerializeField] protected int damage = 1;
    protected float nextAttackTime;
    
    public abstract void Attack();

    protected bool CanAttack()
    {
        return Time.time >= nextAttackTime;
    }
}