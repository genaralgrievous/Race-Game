using UnityEngine;
using System;

/// <summary>
/// Singleton that manages the player's inventory state:
/// coin count, current power-up, lap progress, and race position.
/// Other scripts read/write through this central manager.
/// </summary>
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    // ── Backend State ──────────────────────────────────────
    [Header("Coins")]
    public int coinCount = 0;

    [Header("Power-Up")]
    public PowerUpType currentPowerUp = PowerUpType.None;

    [Header("Race Progress")]
    public int currentLap = 0;
    public int totalLaps = 5;
    public int racePosition = 1;      // 1st, 2nd, 3rd …
    public float currentSpeed = 0f;

    // ── Events (UI subscribes to these) ────────────────────
    public event Action<int> OnCoinsChanged;
    public event Action<PowerUpType> OnPowerUpChanged;
    public event Action<int> OnLapChanged;
    public event Action<int> OnPositionChanged;
    public event Action<float> OnSpeedChanged;

    // ───────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ── Public API ─────────────────────────────────────────
    public void AddCoins(int amount)
    {
        coinCount += amount;
        OnCoinsChanged?.Invoke(coinCount);
    }

    public void SetPowerUp(PowerUpType type)
    {
        // Don't overwrite an existing power-up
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

    public void CompleteLap()
    {
        currentLap++;
        OnLapChanged?.Invoke(currentLap);
    }

    public void SetPosition(int pos)
    {
        racePosition = pos;
        OnPositionChanged?.Invoke(pos);
    }

    public void SetSpeed(float speed)
    {
        currentSpeed = speed;
        OnSpeedChanged?.Invoke(speed);
    }

    public void ResetInventory()
    {
        coinCount = 0;
        currentPowerUp = PowerUpType.None;
        currentLap = 0;
        racePosition = 1;
        currentSpeed = 0f;
    }
}
