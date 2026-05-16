using UnityEngine;

/// <summary>
/// Rotating power-up box that grants a random power-up to the player.
/// Respawns after a configurable delay.
/// </summary>
public class PowerUpBox : MonoBehaviour
{
    public float rotateSpeed = 60f;
    public float respawnDelay = 10f;

    private MeshRenderer meshRenderer;
    private Collider col;
    private bool isActive = true;

    void Start()
    {
        // Visual: multicolored cube
        MeshFilter mf = gameObject.GetComponent<MeshFilter>();
        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();
        meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (meshRenderer == null) meshRenderer = gameObject.AddComponent<MeshRenderer>();

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mf.mesh = temp.GetComponent<MeshFilter>().mesh;
        Destroy(temp);

        // Rainbow-ish material
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.2f, 0.8f, 1f); // cyan
        mat.SetFloat("_Metallic", 0.3f);
        mat.SetFloat("_Glossiness", 0.7f);
        meshRenderer.material = mat;

        // Scale & position
        transform.localScale = Vector3.one * 2f;

        // Trigger collider
        BoxCollider bc = gameObject.GetComponent<BoxCollider>();
        if (bc == null) bc = gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = Vector3.one * 1.5f;
        col = bc;
    }

    void Update()
    {
        if (!isActive) return;
        transform.Rotate(Vector3.up + Vector3.right * 0.5f, rotateSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;
        if (other.CompareTag("Player"))
        {
            // Grant random power-up
            PowerUpType[] types = { PowerUpType.SpeedBoost, PowerUpType.Shield, PowerUpType.Projectile };
            PowerUpType chosen = types[Random.Range(0, types.Length)];

            if (InventoryManager.Instance != null)
                InventoryManager.Instance.SetPowerUp(chosen);

            // Deactivate and respawn later
            StartCoroutine(RespawnRoutine());
        }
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
