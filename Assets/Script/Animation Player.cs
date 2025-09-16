using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;

public class AnimationPlayer : MonoBehaviour
{
    private const string RUN = "run";
    private const string JUMP = "jump";
    private const string FALL = "falling";
    private const string GROUNDED = "grounded";
    private const string ATTACK = "attack";
    private const string SWORD = "sword";
    private const string HIT = "hit";
    private const string DEATH = "death";
    private const string ATTACKFIRE = "attackfire";
    private const string SWORDFIRE = "swordfire";

    public static AnimationPlayer Instance {  get; private set; }
    private Animator Animator;
    [SerializeField] private Animator SwordAnimation;

    private void Awake()
    {
        Instance = this;
        Animator = GetComponent<Animator>();
    }
    public void AnimatorRun( bool Value)
    {
        Animator.SetBool(RUN, Value);
    }
    public void AnimatorJump(bool Value)
    {
        Animator.SetBool(JUMP, Value);
    }
    public void AnimatorFall(bool Value)
    {
        Animator.SetBool(FALL, Value);
    }
    public void AnimatorGrounded(bool Value)
    {
        Animator.SetBool(GROUNDED, Value);
    }
    public void AnimationAttack()
    {
        Animator.SetTrigger(ATTACK);
        SwordAnimation.SetTrigger(SWORD);

    }
    public void AnimationAttackFire()
    {
        Animator.SetTrigger(ATTACKFIRE);
        SwordAnimation.SetTrigger(SWORDFIRE);
    }
    public void AnimationDeath()
    {
        Animator.SetTrigger(DEATH);
    }
    public void AnimationHit() 
    {
        Animator.SetTrigger(HIT);
    }


}
