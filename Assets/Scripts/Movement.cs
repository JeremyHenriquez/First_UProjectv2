using System;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public Rigidbody2D RigidBody;
    public Transform GroundCheck;
    public LayerMask layer;
    private bool isFacingLeft = true;
    private float horizontal;
    void Start()
    {
        
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        Vector3 move = Vector3.zero;

        if (Input.GetKeyDown(KeyCode.W) == true && isGrounded()) RigidBody.linearVelocity = new Vector2(RigidBody.linearVelocity.x, 10f);

        transform.position += move * 2 * Time.deltaTime;
        flip();
    }
    void FixedUpdate()
    {
        RigidBody.linearVelocity = new Vector2(horizontal * 8f, RigidBody.linearVelocity.y);
    }
    public bool isGrounded()
    {
        return Physics2D.OverlapCircle(GroundCheck.position,0.2f, layer);
    }
    public void flip()
    {
        if(isFacingLeft && horizontal > 0f || !isFacingLeft && horizontal < 0f)
        {
            isFacingLeft = !isFacingLeft;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        } 
    }
}
