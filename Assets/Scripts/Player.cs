using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Speed of Horizontal Movement")]
    [Range(5,15)]
    [SerializeField] float speed = 1;
    private Vector2 movementInput = Vector2.zero;
    
    [Header("Jumping")]
    [Tooltip("Jumping Height")]
    [Range(0, 100)]
    [SerializeField] float thrust = 300;
    bool grounded = true;
    bool jumped;

    Rigidbody2D rb;
    Animator playerAnimator;
    SpriteRenderer SR;
    
    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        jumped = context.action.triggered;
    }

    void Jump()
    {
        if (jumped && grounded)
        {
            rb.AddForce(transform.up * thrust * 100);
            grounded = false;
        }
    }

    void Move()
    {
        rb.velocity = new Vector2 (movementInput.x*speed, rb.velocity.y);
        if (Mathf.Abs(movementInput.x) > 0.01f)
        {
            playerAnimator.SetBool("Running",true);
        }
        else
        {
            playerAnimator.SetBool("Running",false);
        }

        if (movementInput.x > 0.01f) { SR.flipX = false; }
        if (movementInput.x < -0.01f) { SR.flipX = true; }
        
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D> ();
        playerAnimator = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();
    }

    
    void FixedUpdate()
    {
        Jump();
        Move();

    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "floor")
        {
            grounded = true;
        }
    }
}
