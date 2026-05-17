using UnityEngine;
using System;

// Singleton managing player inventory: coins, power-ups, laps, position
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    public int coinCount = 0;
    public PowerUpType currentPowerUp = PowerUpType.None;
    public int currentLap = 0;
    public int totalLaps = 5;
    public int racePosition = 1;
    public float currentSpeed = 0f;

    // UI subscribes to these events
    public event Action<int> OnCoinsChanged;
    public event Action<PowerUpType> OnPowerUpChanged;
    public event Action<int> OnLapChanged;
    public event Action<int> OnPositionChanged;
    public event Action<float> OnSpeedChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void AddCoins(int amount) { coinCount += amount; OnCoinsChanged?.Invoke(coinCount); }

    public void SetPowerUp(PowerUpType type)
    {
        if (currentPowerUp != PowerUpType.None) return;
        currentPowerUp = type;
        OnPowerUpChanged?.Invoke(currentPowerUp);
    }

    public PowerUpType UsePowerUp()
    {
        PowerUpType used = currentPowerUp;
        currentPowerUp = PowerUpType.None;
        OnPowerUpChanged?.Invoke(currentPowerUp);
        return used;
    }

    public void CompleteLap() { currentLap++; OnLapChanged?.Invoke(currentLap); }
    public void SetPosition(int pos) { racePosition = pos; OnPositionChanged?.Invoke(pos); }
    public void SetSpeed(float speed) { currentSpeed = speed; OnSpeedChanged?.Invoke(speed); }
}
