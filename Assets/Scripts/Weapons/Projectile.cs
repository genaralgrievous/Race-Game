using UnityEngine;

// Red sphere projectile that slows AI cars on impact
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
        // Visual setup
        MeshFilter mf = gameObject.AddComponent<MeshFilter>();
        MeshRenderer mr = gameObject.AddComponent<MeshRenderer>();
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);
        mr.material = ShaderHelper.CreateEmissiveMaterial(Color.red);
        transform.localScale = Vector3.one * 0.8f;

        // Physics setup
        rb = gameObject.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = transform.forward * speed;

        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.radius = 0.5f;
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == owner) return;

        // Slow down the hit car
        CarController aiCar = collision.gameObject.GetComponent<CarController>();
        if (aiCar != null)
        {
            WeaponManager wm = collision.gameObject.GetComponent<WeaponManager>();
            if (wm != null && wm.HasActiveShield()) { Destroy(gameObject); return; }
            aiCar.ApplySlowdown(slowMultiplier, slowDuration);
        }
        Destroy(gameObject);
    }
}
