using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Arrow : MonoBehaviour
{

    public Vector2 velocity = new Vector2(0.0f, 0.0f);
    public GameObject Player;
    public GameObject Enemy;

    public GameObject arrowPrefab;

    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Enemy>(out Enemy enemycomponent))
        {
            enemycomponent.TakeDamage(1);
            Destroy(gameObject);
        }
        if (collision.gameObject.TryGetComponent<Mole>(out Mole moleComponent))
        {
            moleComponent.TakeDamage(1);
            Destroy(gameObject);
        }
        
    }

    void Update()
    {

        Vector2 currentPosition = new Vector2(transform.position.x, transform.position.y);
        Vector2 newPosition = currentPosition + velocity * Time.deltaTime;

        Debug.DrawLine(currentPosition, newPosition, Color.red);

        RaycastHit2D[] hits = Physics2D.LinecastAll(currentPosition, newPosition);

        foreach (RaycastHit2D hit in hits)
        {
            GameObject other = hit.collider.gameObject;

            if (other != Player)
            {


                if (other.CompareTag("Archer"))
                {
                    Destroy(gameObject);

                    Debug.Log(other.name);
                    break;
                }

                if (other.CompareTag("Wall"))
                {
                    Destroy(gameObject);
                    break;
                }
                //if (other.CompareTag("Enemy"))
                {

                    //Destroy(other);
                    //GetComponent<Enemy>().TakeDamage(1f);

                    //GameObject.Find("Enemy").GetComponent<Enemy>().TakeDamage(1);
                    //Debug.Log(other.name);
                    //Destroy(gameObject);
                    //break;
                }
            }


        }


        transform.position = newPosition;
    }

    


}
