using System.Collections;
using System.Collections.Generic; 
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 1f;
    public Collider2D cb;
    Rigidbody2D rb;
    Transform target;
    Vector2 moveDirection;
    public Animator animator;
    private PlayerAwarenessController _playerAwarenessController;
    [SerializeField] float health, maxHealth = 3f;




    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            
            animator.SetBool("Death_treant", true);
            
            Destroy(gameObject, 0.5f);
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();
    }
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.Find("Player").transform;
        health = maxHealth;
    }

    //blah
   

    // Update is called once per frame
    void Update()
    {
        UpdateTargetDirection();

        
    }
    

    private void FixedUpdate()
    {
        if (target)
        {
            rb.velocity = new Vector2(moveDirection.x,moveDirection.y) * moveSpeed;


        }

        
    }
    private void UpdateTargetDirection()
    {
        if (_playerAwarenessController.AwareOfPlayer)
        {
            moveDirection = _playerAwarenessController.DirectionToPlayer;
            animator.SetFloat("Enemy_Vertical", moveDirection.y);
            animator.SetFloat("Enemy_Horizontal", moveDirection.x);


        }
        else
        {
            moveDirection = Vector2.zero;

        }
    }

   
  
}
