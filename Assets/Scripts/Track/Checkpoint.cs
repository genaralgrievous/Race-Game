using UnityEngine;

// Checkpoint trigger for validating lap completion
public class Checkpoint : MonoBehaviour
{
    public int checkpointIndex;
    public bool isFinishLine = false;

    private static int totalCheckpoints = 0;
    private static bool[] checkpointsPassed;

    public static void InitializeCheckpoints(int count)
    {
        totalCheckpoints = count;
        checkpointsPassed = new bool[count];
    }

    public static void ResetCheckpoints()
    {
        if (checkpointsPassed != null)
            for (int i = 0; i < checkpointsPassed.Length; i++)
                checkpointsPassed[i] = false;
    }

    void Start()
    {
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) mr.enabled = false;

        BoxCollider bc = GetComponent<BoxCollider>();
        if (bc == null) bc = gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(20f, 10f, 3f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || checkpointsPassed == null) return;

        // Check if all checkpoints passed for lap completion
        if (isFinishLine)
        {
            bool allPassed = true;
            for (int i = 0; i < totalCheckpoints; i++)
                if (!checkpointsPassed[i] && i != checkpointIndex) { allPassed = false; break; }

            if (allPassed)
            {
                if (InventoryManager.Instance != null) InventoryManager.Instance.CompleteLap();
                if (GameManager.Instance != null) GameManager.Instance.OnPlayerLapComplete();
                ResetCheckpoints();
            }
        }

        if (checkpointIndex >= 0 && checkpointIndex < totalCheckpoints)
            checkpointsPassed[checkpointIndex] = true;
    }
}
