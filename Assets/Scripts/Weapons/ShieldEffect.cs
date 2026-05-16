using UnityEngine;

/// <summary>
/// Transparent blue shield sphere around the player car.
/// Blocks incoming projectiles for a set duration.
/// </summary>
public class ShieldEffect : MonoBehaviour
{
    public float duration = 5f;
    [HideInInspector] public GameObject owner;

    void Start()
    {
        // Visual: transparent blue sphere
        MeshFilter mf = gameObject.AddComponent<MeshFilter>();
        MeshRenderer mr = gameObject.AddComponent<MeshRenderer>();

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);

        // Transparent blue material
        Material mat = new Material(Shader.Find("Standard"));
        mat.SetFloat("_Mode", 3); // Transparent mode
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
        mat.color = new Color(0.2f, 0.5f, 1f, 0.3f);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(0.1f, 0.3f, 0.8f) * 1.5f);
        mr.material = mat;

        // Size: slightly larger than the car
        transform.localScale = Vector3.one * 5f;

        // Trigger collider to block projectiles
        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.5f;

        // Auto-destroy after duration
        Invoke(nameof(DeactivateShield), duration);
    }

    void OnTriggerEnter(Collider other)
    {
        // Destroy incoming projectiles
        Projectile proj = other.GetComponent<Projectile>();
        if (proj != null)
        {
            Destroy(other.gameObject);
        }
    }

    void DeactivateShield()
    {
        // Notify WeaponManager
        if (owner != null)
        {
            WeaponManager wm = owner.GetComponent<WeaponManager>();
            if (wm != null) wm.ClearShieldReference();
        }
        else
        {
            // Shield is child of car
            WeaponManager wm = GetComponentInParent<WeaponManager>();
            if (wm != null) wm.ClearShieldReference();
        }
        Destroy(gameObject);
    }
}
