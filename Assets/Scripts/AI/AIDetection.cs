using UnityEngine;

// Detects player proximity using distance check (no extra colliders)
public class AIDetection : MonoBehaviour
{
    public float detectionRange = 35f;
    private AICarController aiController;
    private Transform playerTransform;

    void Awake()
    {
        aiController = GetComponent<AICarController>();
    }

    void Update()
    {
        // Find player lazily
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
            return;
        }

        if (aiController == null) return;

        // Simple distance check instead of trigger collider
        float dist = Vector3.Distance(transform.position, playerTransform.position);
        aiController.SetAggressive(dist < detectionRange);
    }
}
