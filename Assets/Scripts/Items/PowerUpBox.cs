using UnityEngine;

// Rotating power-up box that grants a random power-up on pickup
public class PowerUpBox : MonoBehaviour
{
    public float rotateSpeed = 60f;
    public float respawnDelay = 10f;
    private MeshRenderer meshRenderer;
    private Collider col;
    private bool isActive = true;

    void Start()
    {
        // Visual setup
        MeshFilter mf = gameObject.GetComponent<MeshFilter>();
        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();
        meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (meshRenderer == null) meshRenderer = gameObject.AddComponent<MeshRenderer>();

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);
        meshRenderer.material = ShaderHelper.CreateMaterial(new Color(0.2f, 0.8f, 1f), 0.3f, 0.7f);
        transform.localScale = Vector3.one * 2f;

        BoxCollider bc = gameObject.GetComponent<BoxCollider>();
        if (bc == null) bc = gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = Vector3.one * 3f;
        col = bc;
    }

    void Update()
    {
        if (isActive) transform.Rotate(Vector3.up + Vector3.right * 0.5f, rotateSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;
        if (!other.CompareTag("Player")) return;

        PowerUpType[] types = { PowerUpType.SpeedBoost, PowerUpType.Shield, PowerUpType.Projectile };
        PowerUpType chosen = types[Random.Range(0, types.Length)];
        Debug.Log("PowerUp PICKED UP: " + chosen);
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.SetPowerUp(chosen);

        StartCoroutine(RespawnRoutine());
    }

    private System.Collections.IEnumerator RespawnRoutine()
    {
        isActive = false;
        meshRenderer.enabled = false;
        col.enabled = false;
        yield return new WaitForSeconds(respawnDelay);
        isActive = true;
        meshRenderer.enabled = true;
        col.enabled = true;
    }
}
