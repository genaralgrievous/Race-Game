using UnityEngine;

// Spawns coin collectibles and power-up boxes at track-defined positions
public class ItemSpawner : MonoBehaviour
{
    void Start()
    {
        TrackGenerator trackGen = FindFirstObjectByType<TrackGenerator>();
        if (trackGen == null) { Debug.LogError("ItemSpawner: No TrackGenerator found!"); return; }

        foreach (Vector3 pos in trackGen.itemSpawnPositions)
        {
            GameObject coin = new GameObject("Coin");
            coin.transform.position = pos;
            coin.AddComponent<Collectible>();
        }

        foreach (Vector3 pos in trackGen.powerUpSpawnPositions)
        {
            GameObject powerUp = new GameObject("PowerUpBox");
            powerUp.transform.position = pos;
            powerUp.AddComponent<PowerUpBox>();
        }
    }
}
