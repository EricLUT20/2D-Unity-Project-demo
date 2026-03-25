using Unity.VisualScripting;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Stats")]
    public float damage;
    public float cooldownDuration;
    float cooldownTimer;
    public float range;
    public float pierce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        cooldownTimer = cooldownDuration;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            Attack();
        }
    }

    protected virtual void Attack()
    {
        cooldownTimer = cooldownDuration;
    }
}
