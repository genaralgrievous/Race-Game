using UnityEngine;

/// <summary>
/// A projectile fired forward from the player car.
/// On collision with an AI car, slows it down temporarily.
/// Self-destructs after a timeout.
/// </summary>
public class Projectile : MonoBehaviour
{
    public float speed = 40f;
    public float lifetime = 5f;
    public float slowDuration = 3f;
    public float slowMultiplier = 0.4f;
    [HideInInspector] public GameObject owner;

    private Rigidbody rb;

    void Start()
    {
        // Visual: red sphere
        MeshFilter mf = gameObject.AddComponent<MeshFilter>();
        MeshRenderer mr = gameObject.AddComponent<MeshRenderer>();

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Color.red;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", Color.red * 2f);
        mr.material = mat;

        transform.localScale = Vector3.one * 0.8f;

        // Physics
        rb = gameObject.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = transform.forward * speed;

        // Collider
        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.radius = 0.5f;

        // Self-destruct timer
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Don't hit the owner
        if (collision.gameObject == owner) return;

        // Hit an AI car → slow it down
        CarController aiCar = collision.gameObject.GetComponent<CarController>();
        if (aiCar != null)
        {
            // Check if AI has a shield (they don't, but future-proof)
            WeaponManager wm = collision.gameObject.GetComponent<WeaponManager>();
            if (wm != null && wm.HasActiveShield()) 
            {
                Destroy(gameObject);
                return;
            }

            aiCar.ApplySlowdown(slowMultiplier, slowDuration);
        }

        Destroy(gameObject);
    }
}
