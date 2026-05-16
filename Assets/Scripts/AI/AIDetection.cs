using UnityEngine;

/// <summary>
/// Detects when the player is nearby and switches the AI car
/// between Wander (normal) and Aggressive (fast) modes.
/// Implements the "wander → approach when noticed" behavior.
/// </summary>
public class AIDetection : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRange = 30f;
    public float aggressiveSpeedMultiplier = 1.3f;

    private AICarController aiController;
    private MeshRenderer meshRenderer;
    private Color normalColor;
    private Color aggressiveColor = new Color(1f, 0.3f, 0.3f); // reddish tint
    private bool playerInRange = false;

    void Awake()
    {
        aiController = GetComponent<AICarController>();

        // Add a sphere trigger collider for detection
        SphereCollider detectionCollider = gameObject.AddComponent<SphereCollider>();
        detectionCollider.isTrigger = true;
        detectionCollider.radius = detectionRange;
    }

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
            normalColor = meshRenderer.material.color;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (aiController != null)
                aiController.SetAggressive(true);

            // Visual feedback: tint the car
            if (meshRenderer != null)
                meshRenderer.material.color = aggressiveColor;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (aiController != null)
                aiController.SetAggressive(false);

            // Restore normal color
            if (meshRenderer != null)
                meshRenderer.material.color = normalColor;
        }
    }

    /// <summary>
    /// Returns whether the player is currently in detection range.
    /// </summary>
    public bool IsPlayerInRange()
    {
        return playerInRange;
    }
}
