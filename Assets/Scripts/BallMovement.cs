
using UnityEngine;
using Unity.MLAgents;

public class BallMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public bool humanControl = true;

    private Rigidbody rb;
    private bool jumpRequested;
    private bool isGrounded;
    private BallAgent agent;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<BallAgent>();

        SetHumanMode();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SetHumanMode();

        if (Input.GetKeyDown(KeyCode.Alpha2))
            SetAIMode();

        if (!humanControl) return;

        if (Input.GetKeyDown(KeyCode.Space))
            jumpRequested = true;
    }

    void FixedUpdate()
    {
        if (!humanControl) return;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(x, 0, z).normalized;

        rb.linearVelocity = new Vector3(
            movement.x * moveSpeed,
            rb.linearVelocity.y,
            movement.z * moveSpeed
        );

        if (jumpRequested && isGrounded)
        {
            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );

            isGrounded = false;
        }

        jumpRequested = false;
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }
    }

    public void SetHumanMode()
    {
        humanControl = true;

        if (agent != null)
            agent.enabled = false;

        Debug.Log("HUMAN MODE");
    }

    public void SetAIMode()
    {
        humanControl = false;

        if (agent != null)
            agent.enabled = true;

        Debug.Log("AI MODE");
    }
}
