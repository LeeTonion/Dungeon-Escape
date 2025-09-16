using System.Collections;
using UnityEngine;
using UnityEditor;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] protected int maxHealth;
    [SerializeField] protected int gems;
    [SerializeField] protected float rangeMove;


    protected Vector3 pointA;
    protected Vector3 pointB;
    protected Vector3 _currentTarget;
    protected Animator animator;

    protected bool isHit = false;
    protected bool isDeath = false;

    public virtual void Init()
    {
        pointA = new Vector3(transform.position.x + rangeMove, transform.position.y, 0);
        pointB = transform.position;
        animator = GetComponentInChildren<Animator>();

    }
    private void Start()
    {
        Init();
    }

    public virtual void Update()
    {
        Die();


        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") && animator.GetBool("inCombat") == false)
            return;

        if (!isDeath) {MoveEnemy(); }
            

    }

    public virtual void MoveEnemy()
    {
        if (!animator.GetBool("inCombat"))
        {

            if (Vector3.Distance(transform.position, pointA) < 0.1f)
            {
                _currentTarget = pointB;
                transform.eulerAngles = new Vector3(0, 180, 0);
            }
            else if (Vector3.Distance(transform.position, pointB) < 0.1f)
            {
                _currentTarget = pointA;
                transform.eulerAngles = new Vector3(0, 0, 0);
            } 
        }
        else
        {
            Vector3 direction = Player.Instance.transform.position - transform.position;
            if (direction.x > 0)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                _currentTarget = pointA;
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
                _currentTarget = pointB;
            }
        }
            if (isHit == false)
            {
                transform.position = Vector3.MoveTowards(transform.position, _currentTarget, speed * Time.deltaTime);
            }  


        float distance = Vector3.Distance(transform.position,Player.Instance.transform.position);
        if (distance > 2)
        {
            isHit = false;
            StartCoroutine(ResetCombat());
        }
    }
    public virtual void Die()
    {
        if (maxHealth <= 0)
        {
            animator.SetTrigger("death");
            isDeath = true;
            Destroy(gameObject, 5);
        }
    }
    IEnumerator ResetCombat()
    {
        yield return new WaitForSeconds(2);
        animator.SetBool("inCombat", false);
    }

 



}
