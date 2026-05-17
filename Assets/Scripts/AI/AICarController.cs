using UnityEngine;
using System.Collections.Generic;

// AI driver that feeds throttle/steer inputs into CarController like a virtual player
[RequireComponent(typeof(CarController))]
public class AICarController : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();
    public int currentWaypointIndex = 0;
    public float waypointThreshold = 12f;
    public float normalSpeed = 30f;
    public float aggressiveSpeed = 36f;
    public bool isAggressive = false;
    public int currentLap = 0;

    private CarController car;
    private float stuckTimer = 0f;
    private float avoidSteerBias = 0f;

    void Awake()
    {
        car = GetComponent<CarController>();

        // Give each AI slightly different speed to prevent bunching
        float variation = Random.Range(-2f, 2f);
        normalSpeed += variation;
        aggressiveSpeed += variation;
    }

    void Start()
    {
        // Stagger starting waypoint index so AIs don't all chase the same point
        if (waypoints.Count > 0)
        {
            int offset = Random.Range(0, 3);
            currentWaypointIndex = Mathf.Min(currentWaypointIndex + offset, waypoints.Count - 1);
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.raceState != GameManager.RaceState.Racing)
        {
            car.throttleInput = 0f;
            car.steerInput = 0f;
            return;
        }

        // Don't drive while stunned
        if (car.isStunned)
        {
            car.throttleInput = 0f;
            car.steerInput = 0f;
            car.brakeInput = false;
            stuckTimer = 0f;
            return;
        }

        if (waypoints.Count == 0) return;

        float targetSpeed = isAggressive ? aggressiveSpeed : normalSpeed;
        car.currentMaxSpeed = targetSpeed;

        NavigateToWaypoint();
        AvoidOtherCars();
        CheckIfStuck();
    }

    void NavigateToWaypoint()
    {
        Transform target = waypoints[currentWaypointIndex];
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        // Advance waypoint when close enough
        if (toTarget.magnitude < waypointThreshold)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
            if (currentWaypointIndex == 0) currentLap++;
            return;
        }

        // Calculate steering angle toward waypoint
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        float angleToTarget = Vector3.SignedAngle(forward, toTarget.normalized, Vector3.up);

        // Smooth steering: proportional to angle, clamped to [-1, 1]
        float steerAmount = Mathf.Clamp(angleToTarget / 30f, -1f, 1f);
        car.steerInput = steerAmount + avoidSteerBias;
        car.steerInput = Mathf.Clamp(car.steerInput, -1f, 1f);

        // Throttle: full forward, slow down on sharp turns
        float turnFactor = 1f - Mathf.Abs(steerAmount) * 0.4f;
        car.throttleInput = turnFactor;

        // Brake on very sharp turns
        car.brakeInput = Mathf.Abs(angleToTarget) > 60f && car.Speed > 15f;
    }

    // Steer away from nearby AI cars to prevent piling
    void AvoidOtherCars()
    {
        avoidSteerBias = 0f;
        float avoidRadius = 8f;

        if (GameManager.Instance == null) return;

        foreach (AICarController other in GameManager.Instance.aiCars)
        {
            if (other == this || other == null) continue;

            Vector3 diff = other.transform.position - transform.position;
            diff.y = 0f;
            float dist = diff.magnitude;

            if (dist < avoidRadius && dist > 0.1f)
            {
                // Determine if the other car is to our left or right
                float side = Vector3.Dot(transform.right, diff.normalized);
                float urgency = 1f - (dist / avoidRadius);

                // Steer away from the other car
                avoidSteerBias -= side * urgency * 0.6f;
            }
        }

        // Also avoid the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 diff = player.transform.position - transform.position;
            diff.y = 0f;
            float dist = diff.magnitude;
            if (dist < avoidRadius && dist > 0.1f)
            {
                float side = Vector3.Dot(transform.right, diff.normalized);
                float urgency = 1f - (dist / avoidRadius);
                avoidSteerBias -= side * urgency * 0.5f;
            }
        }

        avoidSteerBias = Mathf.Clamp(avoidSteerBias, -0.5f, 0.5f);
    }

    // Detect if stuck and gently reposition
    void CheckIfStuck()
    {
        if (car.Speed < 2f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer > 3f)
            {
                // Nudge forward and skip to next waypoint
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
                Transform target = waypoints[currentWaypointIndex];
                Vector3 dir = (target.position - transform.position).normalized;
                dir.y = 0;
                if (dir.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.LookRotation(dir);
                transform.position += Vector3.up * 0.5f + dir * 3f;
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
    }

    public void SetAggressive(bool aggressive) { isAggressive = aggressive; }

    public void SetWaypoints(List<Transform> wps)
    {
        waypoints = wps;
        float minDist = float.MaxValue;
        for (int i = 0; i < waypoints.Count; i++)
        {
            float dist = Vector3.Distance(transform.position, waypoints[i].position);
            if (dist < minDist) { minDist = dist; currentWaypointIndex = i; }
        }
    }
}
