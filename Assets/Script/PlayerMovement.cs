using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float maxSpeed = 6f;
    public float acceleration = 15f;
    public float JumpForce = 6f;


    Rigidbody rb;
    Vector3 inputDirection;
    bool isLagot; //grounded
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        inputDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")

            );
    

    if(Input.GetKeyDown(KeyCode.Space)&& isLagot)
   
        Jump();
    }

void FixedUpdate()
{
    Move();
}

void Move()
{
    Vector3 targetVelocity=inputDirection.normalized * maxSpeed;
    Vector3 velocityChange = targetVelocity - rb.linearVelocity;
    velocityChange.y = 0;

    rb.AddForce(velocityChange*acceleration,ForceMode.Acceleration);
}

void Jump()
{
    rb.linearVelocity = new Vector3(rb.linearVelocity.x, JumpForce, rb.linearVelocity.z);
        isLagot = false;
}
void OnCollisionEnter(Collision collision)
{
    if (collision.gameObject.CompareTag("Ground"))
        isLagot = true;
}
        
}


