using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 3f;
    public Rigidbody2D rb;
    

    public Animator animator;

    public GameObject crosshair;
    public GameObject arrowPrefab;

    public float crosshairDistance = 1f;
    public float aimingBasePenalty = 1f;

    public bool endOfAiming;
    public bool isAiming;

    public float arrowBaseSpeed = 1f;


    Vector2 movement;

    [SerializeField] float dashSpeed = 10f;
    [SerializeField] float dashDuration = 1f;
    [SerializeField] float dashCooldown = 1f;
     

    bool isDashing;
    bool canDash = true;
    

    


    private void Start()
    {
        canDash = true;
        
    }
    void Update()
    {   // Update is called once per frame

        // INPUT
        processInputs();
        ShootandAim();
        Animator();


        if (isDashing)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space) && canDash)
        {
            StartCoroutine(Dash());
        }
        // crosshair position (aim)
       
    }

    private void FixedUpdate()
    {
        // Movement

        MoveandDash();
        //rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);


    }


    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        rb.velocity = new Vector2(movement.x * dashSpeed, movement.y * dashSpeed);
        yield return new WaitForSeconds(dashDuration);
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }


   private void processInputs()
   {


        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();

        
        

        endOfAiming = Input.GetButtonUp("Fire1");
        isAiming = Input.GetButton("Fire1");

    }
    private void AimingYes()
    {
        isAiming = true; 
        endOfAiming = false;
       
    }

    private void AimingNo()
    {
        endOfAiming =true;
        isAiming=false;
        
    }


    private void ShootandAim()
    {

        Vector2 shootingDirection = crosshair.transform.localPosition;
        shootingDirection.Normalize();


        if (isAiming)
        {   
            crosshair.SetActive(true);
            animator.SetFloat("Aim_Vertical", shootingDirection.y);
            animator.SetFloat("Aim_Horizontal", shootingDirection.x);



            animator.SetBool("Aim", true);
            moveSpeed *= aimingBasePenalty;
            animator.SetFloat("AimingState", 1f);


        }
        if (isAiming == false)
        {   crosshair.SetActive(false);
            animator.SetFloat("AimingState", 0f);
            animator.SetBool("Aim", false);
        }

        if (movement != Vector2.zero)
        {
            crosshair.transform.localPosition = movement * crosshairDistance;
        }

        if (endOfAiming)
        {
            GameObject arrow = Instantiate(arrowPrefab, transform.position, Quaternion.identity);
            Arrow arrowScript = arrow.GetComponent<Arrow>();
            arrowScript.Player = gameObject;
            arrowScript.velocity = shootingDirection * arrowBaseSpeed;
            arrow.transform.Rotate(0, 0, Mathf.Atan2(shootingDirection.y, shootingDirection.x) * Mathf.Rad2Deg);
            Destroy(arrow, 2.0f);

        }
    }

    private void Animator()
    {

        animator.SetFloat("Horizontal", movement.x);
        animator.SetFloat("Vertical", movement.y);
        animator.SetFloat("Speed", movement.sqrMagnitude);

    }
    private void MoveandDash() 
    {
        if (isDashing)
        {
            return;
        }
        if (isAiming == false)
        {
            canDash = true;
            rb.velocity = new Vector2(movement.x * moveSpeed, movement.y * moveSpeed);
        }
        else
        {
            canDash = false;
            rb.velocity = Vector2.zero;
        }

    }

    
}

