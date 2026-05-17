using UnityEngine;

// Rotating golden coin that awards points on pickup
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

        // Visual setup
        MeshFilter mf = gameObject.GetComponent<MeshFilter>();
        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();
        MeshRenderer mr = gameObject.GetComponent<MeshRenderer>();
        if (mr == null) mr = gameObject.AddComponent<MeshRenderer>();

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);
        mr.material = ShaderHelper.CreateMaterial(new Color(1f, 0.84f, 0f), 0.8f, 0.9f);
        transform.localScale = Vector3.one * 1.2f;

        SphereCollider col = gameObject.GetComponent<SphereCollider>();
        if (col == null) col = gameObject.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 1f;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (InventoryManager.Instance != null) InventoryManager.Instance.AddCoins(coinValue);
            Destroy(gameObject);
        }
    }
}
