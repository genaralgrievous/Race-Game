using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// AI car controller that follows waypoints around the track.
/// Has two modes: Wander (normal speed) and Aggressive (faster when player is near).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class AICarController : MonoBehaviour
{
    [Header("Waypoints")]
    public List<Transform> waypoints = new List<Transform>();
    public int currentWaypointIndex = 0;
    public float waypointThreshold = 8f;

    [Header("Driving")]
    public float normalSpeed = 18f;
    public float aggressiveSpeed = 24f;
    public float steerStrength = 3f;
    public float acceleration = 20f;

    [Header("State")]
    public bool isAggressive = false;

    [Header("Race Progress")]
    public int currentLap = 0;
    public int totalCheckpoints = 0;
    public int checkpointsPassed = 0;

    private Rigidbody rb;
    private float currentTargetSpeed;
    private CarController carController;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = 2f;
        rb.angularDamping = 5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        carController = GetComponent<CarController>();

        currentTargetSpeed = normalSpeed;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.raceState != GameManager.RaceState.Racing)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        if (waypoints.Count == 0) return;

        currentTargetSpeed = isAggressive ? aggressiveSpeed : normalSpeed;

        // If we have a CarController, let's use slowdown mechanics
        if (carController != null)
        {
            currentTargetSpeed = Mathf.Min(currentTargetSpeed, carController.currentMaxSpeed);
        }

        NavigateToWaypoint();
    }

    void NavigateToWaypoint()
    {
        Transform target = waypoints[currentWaypointIndex];
        Vector3 direction = (target.position - transform.position);
        direction.y = 0; // keep on the horizontal plane
        float distance = direction.magnitude;

        if (distance < waypointThreshold)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
            
            // Track lap completion (every full cycle of waypoints)
            if (currentWaypointIndex == 0)
            {
                currentLap++;
            }
            return;
        }

        // Steer toward waypoint
        Vector3 targetDir = direction.normalized;
        Quaternion targetRotation = Quaternion.LookRotation(targetDir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, steerStrength * Time.fixedDeltaTime);

        // Accelerate
        float speed = rb.linearVelocity.magnitude;
        if (speed < currentTargetSpeed)
        {
            rb.AddForce(transform.forward * acceleration, ForceMode.Acceleration);
        }

        // Clamp speed
        if (speed > currentTargetSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * currentTargetSpeed;
        }
    }

    /// <summary>
    /// Set to aggressive mode (called by AIDetection).
    /// </summary>
    public void SetAggressive(bool aggressive)
    {
        isAggressive = aggressive;
    }

    /// <summary>
    /// Assign waypoints from the track generator.
    /// </summary>
    public void SetWaypoints(List<Transform> wps)
    {
        waypoints = wps;
        // Find the closest waypoint to start from
        float minDist = float.MaxValue;
        for (int i = 0; i < waypoints.Count; i++)
        {
            float dist = Vector3.Distance(transform.position, waypoints[i].position);
            if (dist < minDist)
            {
                minDist = dist;
                currentWaypointIndex = i;
            }
        }
    }
}
