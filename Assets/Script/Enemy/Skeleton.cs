using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton :Enemy,IDamageable
{
    [SerializeField] private GameObject Diamonds;
    public int Health { get; set; }
    public void Damage()
    {
        Health -= Player.Instance.damageAttack ;
        animator.SetTrigger("hit");
        isHit = true;
        animator.SetBool("inCombat", true);

        if (Health < 1)
        {
            isDeath = true;
            animator.SetTrigger("death");
            this.gameObject.GetComponent<Collider2D>().enabled = false;
            GameObject Diamond = Instantiate(Diamonds,transform.position,Quaternion.identity) as GameObject;
            Diamond.GetComponent<Diamond>().spawmDiamond = gems;
        }

    }

    public override void Init()
    {
        base.Init();
        Health = base.maxHealth;
    }

}
