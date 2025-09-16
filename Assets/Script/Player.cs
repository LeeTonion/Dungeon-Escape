using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    private Rigidbody2D rb;
    private BoxCollider2D coll;
    

    
    private bool isWalk;
    private bool isJumping = false;
    private bool isFalling;
    private bool isGrounded;
    private bool isDeath;

    public bool hasSwordFire = false;
    public bool hasKey;
    

    [SerializeField] private float jumpForce;
    [SerializeField] private float speedMove;
    [SerializeField] public int damageAttack { private set; get; }
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private GameObject sword;
    [SerializeField] public float maxHealth;
    [SerializeField] public int Diamond;





    private void Awake()
    {
        Instance= this;

        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();



    }
    private void Start()
    {
        isGrounded = true;
        InputManager.Instance.OnPlayerJump += InputManager_OnPlayerJump;
        InputManager.Instance.OnPlayerAttack += InputManager_OnPlayerAttack;
    }

    private void InputManager_OnPlayerAttack(object sender, System.EventArgs e)
    {

        Attack();
    }

    private void InputManager_OnPlayerJump(object sender, System.EventArgs e)
    {
        if (IsGrounding() && isGrounded == true)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void Update()
    {
        if (isDeath) { return; }
        CheckStateJump();
        CheckAnimation();
        Move();
        Flip();
        
    }


    private void Move()
    {
        rb.velocity = new Vector2(InputManager.Instance.ValueMove() * speedMove , rb.velocity.y);
        if (rb.velocity.x != 0  && IsGrounding())
        {
            
            isWalk = true;
        }
        else
        {
            isWalk = false;
        }
        
    }


    private bool IsGrounding()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f,groundLayer);
    }


    public bool IsWalking()
    {
        return isWalk;
    }

    public bool IsJumping()
    {
        return isJumping;
    }
    public bool IsGrounded()
    {
        return isGrounded;
    }
    public bool IsFalling()
    {
        return isFalling;
    }


    private void CheckStateJump()
    {
        if (rb.velocity.y > 5)
        {
            isGrounded = false;
            isJumping = true;
            isFalling = false;

        }
        else if (rb.velocity.y < 5 && !IsGrounding())
        {
            isGrounded = false ;
            isJumping =false;
            isFalling = true;

        }
        else if (IsGrounding())
        {
            isJumping=false;
            isGrounded = true;
            isFalling = false;

        }
    }
    private void TakeDamage()
    {
        maxHealth --;

    }
    private void Flip()
    {
        if (rb.velocity.x < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if(rb.velocity.x > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
    }
    private void Attack()
    {
        if (isFalling || isJumping || isWalk) { return; }

        if (hasSwordFire)
        {
            AnimationPlayer.Instance.AnimationAttackFire();
        }
        else 
        {
            AnimationPlayer.Instance.AnimationAttack();
        }
        
    }
    private void CheckAnimation()
    {
        AnimationPlayer.Instance.AnimatorRun(isWalk);
        AnimationPlayer.Instance.AnimatorJump(isJumping);
        AnimationPlayer.Instance.AnimatorFall(isFalling);
        AnimationPlayer.Instance.AnimatorGrounded(isGrounded);
    }


    public int GetDamageAttack()
    {
        return damageAttack;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("EnemyAttack") )
        {

            AnimationPlayer.Instance.AnimationHit();
            TakeDamage();
            if (maxHealth < 1)
            {
                Die();
            }

        }
    }


    public int SetDiamond( int value)
    {
        Diamond += value;
        return Diamond;
    }
    private void Die()
    {
        isDeath = true;
        this.gameObject.GetComponent<Collider2D>().enabled = false;
        AnimationPlayer.Instance.AnimationDeath();
    }
    public int SetAttackDamage( int value)
    {
        damageAttack += value;
        return damageAttack;
    }
    public float SetJumpFocre(int value)
    {
        jumpForce += value;
        return jumpForce;
    }

}
