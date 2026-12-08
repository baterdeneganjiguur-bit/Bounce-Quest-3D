
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class BallAgent : Agent
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float jumpCooldown = 0.8f;
    public float lowWallCheckDistance = 2f;
    public float rayLength = 6f;

    public StarSpawner starSpawner;
    public Transform finishPoint;

    private Rigidbody rb;
    private Vector3 startPosition;
    private GameObject[] stars;
    private StarCollect starCollect;

    private float previousDistance;
    private float lastJumpTime = -10f;
    private bool isGrounded;
    private bool episodeEnded;

    private readonly Vector3[] directions =
    {
        Vector3.forward,
        Vector3.back,
        Vector3.left,
        Vector3.right,
        new Vector3(1, 0, 1).normalized,
        new Vector3(-1, 0, 1).normalized,
        new Vector3(1, 0, -1).normalized,
        new Vector3(-1, 0, -1).normalized
    };

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();
    }

    public override void Initialize()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        startPosition = transform.position;
        starCollect = GetComponent<StarCollect>();

        if (starSpawner != null)
            stars = starSpawner.stars;
        else
            Debug.LogError("StarSpawner is not assigned!");

        if (finishPoint == null)
            Debug.LogError("Finish Point is not assigned!");
    }

    public override void OnEpisodeBegin()
    {
        episodeEnded = false;
        isGrounded = false;
        lastJumpTime = -10f;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPosition;

        if (starSpawner != null)
            starSpawner.SpawnStars();

        if (starCollect != null)
            starCollect.ResetProgress();

        previousDistance = GetTargetDistance();
    }

    private Vector3 GetTargetPosition()
    {
        GameObject nearest = null;
        float nearestDistance = float.MaxValue;

        if (stars != null)
        {
            foreach (GameObject star in stars)
            {
                if (star == null || !star.activeInHierarchy)
                    continue;

                float distance = Vector3.Distance(
                    transform.position,
                    star.transform.position
                );

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = star;
                }
            }
        }

        if (nearest != null)
            return nearest.transform.position;

        return finishPoint != null
            ? finishPoint.position
            : transform.position;
    }

    private float GetTargetDistance()
    {
        return Vector3.Distance(
            transform.position,
            GetTargetPosition()
        );
    }

    public void UpdateStarDistance()
    {
        previousDistance = GetTargetDistance();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.position);
        sensor.AddObservation(rb.linearVelocity);

        Vector3 targetDirection =
            GetTargetPosition() - transform.position;

        sensor.AddObservation(targetDirection.normalized);
        sensor.AddObservation(targetDirection.magnitude);

        Vector3 origin =
            transform.position + Vector3.up * 0.2f;

        foreach (Vector3 direction in directions)
        {
            float distance = rayLength;

            if (Physics.Raycast(
                origin,
                direction,
                out RaycastHit hit,
                rayLength))
            {
                if (hit.collider.CompareTag("Wall") ||
                    hit.collider.CompareTag("LowWall"))
                {
                    distance = hit.distance;
                }
            }

            sensor.AddObservation(distance / rayLength);
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (rb.linearVelocity.y > 0.2f)
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }
    }

    private bool LowWallAhead(Vector3 direction)
    {
        Vector3 origin =
            transform.position + Vector3.up * 0.2f;

        if (Physics.Raycast(
            origin,
            direction,
            out RaycastHit hit,
            lowWallCheckDistance))
        {
            return hit.collider.CompareTag("LowWall");
        }

        return false;
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        if (episodeEnded)
            return;

        float x = actions.ContinuousActions[0];
        float z = actions.ContinuousActions[1];

        Vector3 movement = Vector3.ClampMagnitude(
            new Vector3(x, 0f, z), 1f
        );

        rb.linearVelocity = new Vector3(
            movement.x * moveSpeed,
            rb.linearVelocity.y,
            movement.z * moveSpeed
        );

        // Automatically jump when approaching a LowWall
        if (movement.sqrMagnitude > 0.1f &&
            LowWallAhead(movement) &&
            isGrounded &&
            Time.time - lastJumpTime >= jumpCooldown)
        {
            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );

            isGrounded = false;
            lastJumpTime = Time.time;
        }

        float distance = GetTargetDistance();

        AddReward(
            (previousDistance - distance) * 0.05f
        );

        previousDistance = distance;
        AddReward(-0.001f);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.ContinuousActions;

        actions[0] = Input.GetAxis("Horizontal");
        actions[1] = Input.GetAxis("Vertical");
        actions[2] = 0f;
    }

    private void FixedUpdate()
    {
        if (episodeEnded)
            return;

        if (transform.position.y < -2f)
        {
            FinishEpisode(-1f, "BALL FELL");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall") ||
            collision.gameObject.CompareTag("LowWall"))
        {
            AddReward(-0.1f);
        }
    }

    public void FinishEpisode(float reward, string reason)
    {
        if (episodeEnded)
            return;

        episodeEnded = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Debug.Log(reason);
        AddReward(reward);
        EndEpisode();
    }
}
