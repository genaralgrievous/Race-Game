using UnityEngine;

/// <summary>
/// Rotating golden coin collectible.
/// Awards coins to the player's inventory on pickup.
/// </summary>
public class Collectible : MonoBehaviour
{
    public int coinValue = 1;
    public float rotateSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.3f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;

        // Visual: make it a golden sphere
        MeshFilter mf = gameObject.GetComponent<MeshFilter>();
        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();
        MeshRenderer mr = gameObject.GetComponent<MeshRenderer>();
        if (mr == null) mr = gameObject.AddComponent<MeshRenderer>();

        // Use a sphere mesh from a temporary primitive
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);

        // Golden material
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(1f, 0.84f, 0f); // gold
        mat.SetFloat("_Metallic", 0.8f);
        mat.SetFloat("_Glossiness", 0.9f);
        mr.material = mat;

        // Scale
        transform.localScale = Vector3.one * 1.2f;

        // Trigger collider
        SphereCollider col = gameObject.GetComponent<SphereCollider>();
        if (col == null) col = gameObject.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 1f;
    }

    void Update()
    {
        // Rotate
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        // Bob up and down
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (InventoryManager.Instance != null)
                InventoryManager.Instance.AddCoins(coinValue);

            Destroy(gameObject);
        }
    }
}
