using UnityEngine;

/// <summary>
/// Rigidbody-based car controller.
/// Handles acceleration, braking, steering, and drag-based deceleration.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Driving")]
    public float acceleration = 30f;
    public float maxSpeed = 25f;
    public float brakeForce = 50f;
    public float steerSpeed = 80f;

    [Header("Physics")]
    public float groundDrag = 2f;
    public float airDrag = 0.5f;
    public float downForce = 100f;

    // Runtime
    [HideInInspector] public float currentMaxSpeed;   // can be boosted
    private Rigidbody rb;
    private bool isGrounded;

    // Input (set by PlayerInput or AI)
    [HideInInspector] public float throttleInput;     // -1 to 1
    [HideInInspector] public float steerInput;        // -1 to 1
    [HideInInspector] public bool brakeInput;

    public float Speed => rb != null ? rb.linearVelocity.magnitude : 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = groundDrag;
        rb.angularDamping = 5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        currentMaxSpeed = maxSpeed;
    }

    void FixedUpdate()
    {
        GroundCheck();
        ApplyThrottle();
        ApplySteering();
        ApplyBrake();
        ApplyDownForce();
        ClampSpeed();

        // Report speed to inventory for HUD
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.SetSpeed(Speed);
    }

    void GroundCheck()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.2f);
        rb.linearDamping = isGrounded ? groundDrag : airDrag;
    }

    void ApplyThrottle()
    {
        if (!isGrounded) return;
        if (Mathf.Abs(throttleInput) > 0.01f)
        {
            Vector3 force = transform.forward * throttleInput * acceleration;
            rb.AddForce(force, ForceMode.Acceleration);
        }
    }

    void ApplySteering()
    {
        if (!isGrounded) return;
        if (Speed < 0.5f) return; // no steering when stationary

        float steerAmount = steerInput * steerSpeed * Time.fixedDeltaTime;
        Quaternion rotation = Quaternion.Euler(0f, steerAmount, 0f);
        rb.MoveRotation(rb.rotation * rotation);
    }

    void ApplyBrake()
    {
        if (!isGrounded) return;
        if (brakeInput && Speed > 0.1f)
        {
            Vector3 brakeDir = -rb.linearVelocity.normalized * brakeForce;
            rb.AddForce(brakeDir, ForceMode.Acceleration);
        }
    }

    void ApplyDownForce()
    {
        rb.AddForce(-Vector3.up * downForce * Speed * 0.01f, ForceMode.Force);
    }

    void ClampSpeed()
    {
        if (rb.linearVelocity.magnitude > currentMaxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * currentMaxSpeed;
        }
    }

    /// <summary>
    /// Temporarily boost max speed (called by WeaponManager).
    /// </summary>
    public void ApplySpeedBoost(float multiplier, float duration)
    {
        StartCoroutine(SpeedBoostRoutine(multiplier, duration));
    }

    private System.Collections.IEnumerator SpeedBoostRoutine(float multiplier, float duration)
    {
        currentMaxSpeed = maxSpeed * multiplier;
        yield return new WaitForSeconds(duration);
        currentMaxSpeed = maxSpeed;
    }

    /// <summary>
    /// Slow down the car temporarily (called when hit by projectile).
    /// </summary>
    public void ApplySlowdown(float multiplier, float duration)
    {
        StartCoroutine(SlowdownRoutine(multiplier, duration));
    }

    private System.Collections.IEnumerator SlowdownRoutine(float multiplier, float duration)
    {
        currentMaxSpeed = maxSpeed * multiplier;
        rb.linearVelocity *= 0.3f;
        yield return new WaitForSeconds(duration);
        currentMaxSpeed = maxSpeed;
    }
}
