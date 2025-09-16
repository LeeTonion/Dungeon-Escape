using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyToCastle : Item
{
    public override void Effect()
    {
        Player.Instance.hasKey = true; 
    }
}
