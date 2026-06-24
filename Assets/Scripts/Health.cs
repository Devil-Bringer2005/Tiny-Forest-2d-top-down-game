using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public GameObject Player;
    public Animator animator;
    public float health;
    public float numOfHearts;

    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    public float currenthealth {  get; private set; }
    
    private void Awake()
    {
        currenthealth = health;
    }

    public void TakeDamage(float _damage)
    {
        health -= _damage;
        if (health <= 0)
        {
            animator.SetBool("Player_dead",true);
            Destroy(Player,0.5f);
        }


    }
   
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Enemy>(out Enemy enemycomponent))
        {
            TakeDamage(1);
        }
        if (collision.gameObject.TryGetComponent<Mole>(out Mole moleComponent))
        {
            TakeDamage(1);
            
        }

    }


    private void Update()
    {   

        


        if (health > numOfHearts)
        {
            health = numOfHearts;
        }


        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < health)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
            if (i < numOfHearts)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }

        }   
    }

}



