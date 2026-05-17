using UnityEngine;

// Arcade car physics with stun-on-collision mechanic
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public float acceleration = 25f;
    public float maxSpeed = 38f;
    public float brakeDeceleration = 35f;
    public float steerSpeed = 80f;
    public float deceleration = 12f;
    public float stunDuration = 2f;
    public float stunCooldown = 3f;

    [HideInInspector] public float currentMaxSpeed;
    [HideInInspector] public float throttleInput;
    [HideInInspector] public float steerInput;
    [HideInInspector] public bool brakeInput;
    [HideInInspector] public bool isStunned = false;

    private Rigidbody rb;
    private float currentSpeed = 0f;
    private float flipTimer = 0f;
    private float stunTimer = 0f;
    private float stunCooldownTimer = 0f;
    private MeshRenderer[] bodyRenderers;
    private Color[] originalColors;

    public float Speed => Mathf.Abs(currentSpeed);

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 10f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.useGravity = true;
        currentMaxSpeed = maxSpeed;
    }

    void Start()
    {
        // Cache body renderers for stun flash effect
        bodyRenderers = GetComponentsInChildren<MeshRenderer>();
        originalColors = new Color[bodyRenderers.Length];
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            if (bodyRenderers[i].material.HasProperty("_BaseColor"))
                originalColors[i] = bodyRenderers[i].material.GetColor("_BaseColor");
            else if (bodyRenderers[i].material.HasProperty("_Color"))
                originalColors[i] = bodyRenderers[i].material.GetColor("_Color");
            else
                originalColors[i] = Color.white;
        }
    }

    void FixedUpdate()
    {
        // Update cooldown
        if (stunCooldownTimer > 0f)
            stunCooldownTimer -= Time.fixedDeltaTime;

        // Handle stun state
        if (isStunned)
        {
            stunTimer -= Time.fixedDeltaTime;
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, 30f * Time.fixedDeltaTime);
            Vector3 fv = transform.forward * currentSpeed;
            rb.linearVelocity = new Vector3(fv.x, rb.linearVelocity.y, fv.z);
            rb.angularVelocity = Vector3.zero;

            // Flash effect
            float flash = Mathf.Sin(stunTimer * 15f) > 0 ? 1f : 0f;
            SetBodyColor(flash > 0.5f ? Color.red : Color.yellow);

            if (stunTimer <= 0f)
            {
                isStunned = false;
                stunCooldownTimer = stunCooldown;
                RestoreBodyColors();
            }

            if (InventoryManager.Instance != null)
                InventoryManager.Instance.SetSpeed(Speed);
            return;
        }

        bool grounded = Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 2.5f);

        if (grounded)
        {
            if (Mathf.Abs(throttleInput) > 0.01f)
                currentSpeed += throttleInput * acceleration * Time.fixedDeltaTime;
            else
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.fixedDeltaTime);

            if (brakeInput)
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, brakeDeceleration * Time.fixedDeltaTime);

            currentSpeed = Mathf.Clamp(currentSpeed, -currentMaxSpeed * 0.3f, currentMaxSpeed);

            if (Mathf.Abs(currentSpeed) > 1f)
            {
                float speedFactor = Mathf.Clamp01(Mathf.Abs(currentSpeed) / currentMaxSpeed);
                float turnAmount = steerInput * steerSpeed * (0.5f + 0.5f * speedFactor) * Time.fixedDeltaTime;
                if (currentSpeed < 0) turnAmount = -turnAmount;
                transform.Rotate(0f, turnAmount, 0f);
            }

            Vector3 forwardVel = transform.forward * currentSpeed;
            rb.linearVelocity = new Vector3(forwardVel.x, Mathf.Min(rb.linearVelocity.y, 1f), forwardVel.z);
        }
        else
        {
            currentSpeed *= 0.98f;
            Vector3 forwardVel = transform.forward * currentSpeed;
            rb.linearVelocity = new Vector3(forwardVel.x, rb.linearVelocity.y, forwardVel.z);
        }

        if (rb.linearVelocity.y > 2f)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 2f, rb.linearVelocity.z);

        Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
        localVel.x *= 0.85f;
        rb.linearVelocity = transform.TransformDirection(localVel);
        rb.angularVelocity = Vector3.zero;

        CheckFlipReset();

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.SetSpeed(Speed);
    }

    // Car-to-car collision: the slower car gets stunned
    void OnCollisionEnter(Collision collision)
    {
        CarController otherCar = collision.gameObject.GetComponent<CarController>();
        if (otherCar == null) return;
        if (stunCooldownTimer > 0f || isStunned) return;
        if (otherCar.isStunned) return;

        // The slower car gets stunned
        if (Speed <= otherCar.Speed)
            ApplyStun();
    }

    public void ApplyStun()
    {
        if (isStunned || stunCooldownTimer > 0f) return;
        isStunned = true;
        stunTimer = stunDuration;
        currentSpeed *= 0.1f;
    }

    void SetBodyColor(Color color)
    {
        if (bodyRenderers == null) return;
        foreach (MeshRenderer mr in bodyRenderers)
        {
            if (mr == null) continue;
            if (mr.material.HasProperty("_BaseColor")) mr.material.SetColor("_BaseColor", color);
            if (mr.material.HasProperty("_Color")) mr.material.SetColor("_Color", color);
        }
    }

    void RestoreBodyColors()
    {
        if (bodyRenderers == null || originalColors == null) return;
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            if (bodyRenderers[i] == null) continue;
            if (bodyRenderers[i].material.HasProperty("_BaseColor"))
                bodyRenderers[i].material.SetColor("_BaseColor", originalColors[i]);
            if (bodyRenderers[i].material.HasProperty("_Color"))
                bodyRenderers[i].material.SetColor("_Color", originalColors[i]);
        }
    }

    void CheckFlipReset()
    {
        bool isFlipped = Vector3.Dot(transform.up, Vector3.up) < 0.3f;
        bool isFallen = transform.position.y < -10f;

        if (isFlipped || isFallen)
        {
            flipTimer += Time.fixedDeltaTime;
            if (flipTimer > 1.5f)
            {
                Vector3 resetPos = isFallen
                    ? new Vector3(transform.position.x, 3f, transform.position.z)
                    : transform.position + Vector3.up * 2f;
                transform.position = resetPos;
                transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                currentSpeed = 0f;
                flipTimer = 0f;
            }
        }
        else { flipTimer = 0f; }
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    { StartCoroutine(BoostRoutine(multiplier, duration)); }

    private System.Collections.IEnumerator BoostRoutine(float multiplier, float duration)
    {
        currentMaxSpeed = maxSpeed * multiplier;
        yield return new WaitForSeconds(duration);
        currentMaxSpeed = maxSpeed;
    }

    public void ApplySlowdown(float multiplier, float duration)
    { StartCoroutine(SlowRoutine(multiplier, duration)); }

    private System.Collections.IEnumerator SlowRoutine(float multiplier, float duration)
    {
        currentMaxSpeed = maxSpeed * multiplier;
        currentSpeed *= 0.3f;
        yield return new WaitForSeconds(duration);
        currentMaxSpeed = maxSpeed;
    }
}
