using UnityEngine;

// Transparent blue shield sphere that blocks incoming projectiles
public class ShieldEffect : MonoBehaviour
{
    public float duration = 5f;
    [HideInInspector] public GameObject owner;

    void Start()
    {
        // Visual setup
        MeshFilter mf = gameObject.AddComponent<MeshFilter>();
        MeshRenderer mr = gameObject.AddComponent<MeshRenderer>();
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);
        mr.material = ShaderHelper.CreateTransparentMaterial(new Color(0.2f, 0.5f, 1f, 0.3f));
        transform.localScale = Vector3.one * 5f;

        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.5f;

        Invoke(nameof(DeactivateShield), duration);
    }

    void OnTriggerEnter(Collider other)
    {
        Projectile proj = other.GetComponent<Projectile>();
        if (proj != null) Destroy(other.gameObject);
    }

    void DeactivateShield()
    {
        // Notify owner's WeaponManager
        WeaponManager wm = owner != null ? owner.GetComponent<WeaponManager>() : GetComponentInParent<WeaponManager>();
        if (wm != null) wm.ClearShieldReference();
        Destroy(gameObject);
    }
}
