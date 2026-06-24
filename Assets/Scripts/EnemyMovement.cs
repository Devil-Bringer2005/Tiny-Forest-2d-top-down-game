using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Animator animator;
    public Transform player;
    [SerializeField] private float _speed;
    
    
    
    private PlayerAwarenessController _playerAwarenessController;
    private Rigidbody2D _rigidbody;
    
    Vector2 _targetDirection;
    
    
    // Start is called before the first frame update
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();
    }

    
    void Update()
    {
        
        Vector3 direction = player.position - transform.position;
        Debug.Log(direction);
        
        direction.Normalize();

        animator.SetFloat("Enemy_Horizontal", direction.x);
        animator.SetFloat("Enemy_Vertical",direction.y);


    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        UpdateTargetDirection();
        
        SetVelocity();

    }

    private void UpdateTargetDirection()
    {
        if (_playerAwarenessController.AwareOfPlayer)
        {
            _targetDirection = _playerAwarenessController.DirectionToPlayer;
            
        }
        else
        {
            _targetDirection = Vector2.zero;
        }
    }

    
    private void SetVelocity() 
    {
        if(_targetDirection == Vector2.zero)
        {
            _rigidbody.velocity = Vector2.zero;
        }
        else
        {
            _rigidbody.velocity = transform.up * _speed;

        }

    }

}
