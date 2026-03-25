using UnityEditor;
using UnityEngine;

public class FireballController : WeaponController
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Attack()
    {
        base.Attack();
        //GameObject spawnedFireball = Instantiate(Resources.Load<GameObject>("Art/weapons/FB000"));
        //spawnedFireball.transform.position = transform.position;
    }
}
