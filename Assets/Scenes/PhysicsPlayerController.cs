using UnityEngine;

public class PhysicsPlayerController : MonoBehaviour
{
    public float moveForce = 20f;
    public float airControlForce = 10f;
    public float maxSpeed = 8f;
    public float jumpForce = 8f;
    public float gravityMultiplier = 2f;

    public Transform Cam;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = false;

        // Unity 2021 equivalents
        rb.drag = 0f;
        rb.angularDrag = 0f;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 camForward = Cam.forward;
        Vector3 camRight = Cam.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * v + camRight * h).normalized;

        bool grounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        if (grounded)
            rb.AddForce(moveDir * moveForce, ForceMode.VelocityChange);
        else
            rb.AddForce(moveDir * airControlForce, ForceMode.VelocityChange);

        // Limit horizontal speed
        Vector3 flatVel = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            flatVel = flatVel.normalized * maxSpeed;
            rb.velocity = new Vector3(flatVel.x, rb.velocity.y, flatVel.z);
        }

        // Infinite jump (no hold-to-fly)
        if (Input.GetButtonDown("Jump"))
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        rb.AddForce(Vector3.down * gravityMultiplier, ForceMode.Acceleration);
    }
}
