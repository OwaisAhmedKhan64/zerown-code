using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Weapon currentWeapon;
    [SerializeField] private KeyCode fireKey = KeyCode.J;

    private PlayerMovement pm;
    private PlayerHealth health;

    private void Awake()
    {
        pm = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
    }

    private void Start()
    {
        if (currentWeapon == null)
        {
            currentWeapon = GetComponent<Weapon>();
        }
    }

    private void Update()
    {
        if (health.IsHurting) return;

        if (Input.GetKeyDown(fireKey) && currentWeapon != null)
        {
            if (pm != null && pm.isIdle())
            {
                currentWeapon.Attack();
            }
        }
    }

    public void EquipWeapon(Weapon newWeapon) // for later
    {
        currentWeapon = newWeapon;
        Debug.Log("Equipped new weapon: " + currentWeapon.name);
    }
}