using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlameSword : Item
{
    [SerializeField] private int BuffDamage;
    public override void Effect()
    {
        Player.Instance.hasSwordFire = true;
        Player.Instance.SetAttackDamage(BuffDamage);
    }
    
}
