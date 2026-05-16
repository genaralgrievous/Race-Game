using UnityEngine;

/// <summary>
/// Checkpoint trigger placed around the track.
/// Tracks which checkpoints the player has passed to validate laps.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    public int checkpointIndex;
    public bool isFinishLine = false;

    private static int nextExpectedCheckpoint = 0;
    private static int totalCheckpoints = 0;
    private static bool[] checkpointsPassed;

    /// <summary>
    /// Initialize the checkpoint system with the total number of checkpoints.
    /// </summary>
    public static void InitializeCheckpoints(int count)
    {
        totalCheckpoints = count;
        nextExpectedCheckpoint = 0;
        checkpointsPassed = new bool[count];
    }

    public static void ResetCheckpoints()
    {
        nextExpectedCheckpoint = 0;
        if (checkpointsPassed != null)
        {
            for (int i = 0; i < checkpointsPassed.Length; i++)
                checkpointsPassed[i] = false;
        }
    }

    void Start()
    {
        // Make the checkpoint invisible
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) mr.enabled = false;

        // Ensure it has a trigger collider
        BoxCollider bc = GetComponent<BoxCollider>();
        if (bc == null) bc = gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(20f, 10f, 3f); // wide gate
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (checkpointsPassed == null) return;

        if (isFinishLine)
        {
            // Check if all other checkpoints were passed
            bool allPassed = true;
            for (int i = 0; i < totalCheckpoints; i++)
            {
                if (checkpointsPassed[i] == false && i != checkpointIndex)
                {
                    allPassed = false;
                    break;
                }
            }

            if (allPassed)
            {
                // Lap complete!
                if (InventoryManager.Instance != null)
                    InventoryManager.Instance.CompleteLap();

                if (GameManager.Instance != null)
                    GameManager.Instance.OnPlayerLapComplete();

                // Reset for next lap
                ResetCheckpoints();
            }
        }

        // Mark this checkpoint as passed
        if (checkpointIndex >= 0 && checkpointIndex < totalCheckpoints)
            checkpointsPassed[checkpointIndex] = true;
    }
}
