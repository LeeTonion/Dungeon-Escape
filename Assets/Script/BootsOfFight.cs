using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BootsOfFight : Item
{
    public override void Effect()
    {
        Player.Instance.SetJumpFocre(2);
    }
}
