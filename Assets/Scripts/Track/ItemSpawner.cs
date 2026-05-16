using UnityEngine;

/// <summary>
/// Spawns coin collectibles and power-up boxes at positions
/// defined by the TrackGenerator.
/// </summary>
public class ItemSpawner : MonoBehaviour
{
    private TrackGenerator trackGen;

    void Start()
    {
        trackGen = FindObjectOfType<TrackGenerator>();
        if (trackGen == null)
        {
            Debug.LogError("ItemSpawner: No TrackGenerator found!");
            return;
        }

        SpawnCoins();
        SpawnPowerUps();
    }

    void SpawnCoins()
    {
        foreach (Vector3 pos in trackGen.itemSpawnPositions)
        {
            GameObject coin = new GameObject("Coin");
            coin.transform.position = pos;
            coin.AddComponent<Collectible>();
        }
    }

    void SpawnPowerUps()
    {
        foreach (Vector3 pos in trackGen.powerUpSpawnPositions)
        {
            GameObject powerUp = new GameObject("PowerUpBox");
            powerUp.transform.position = pos;
            powerUp.AddComponent<PowerUpBox>();
        }
    }
}
