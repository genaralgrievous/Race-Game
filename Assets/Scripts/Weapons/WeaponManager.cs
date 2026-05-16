using UnityEngine;

/// <summary>
/// Manages using the player's current power-up.
/// Attached to the player car alongside CarController.
/// </summary>
public class WeaponManager : MonoBehaviour
{
    [Header("Speed Boost")]
    public float boostMultiplier = 2f;
    public float boostDuration = 3f;

    [Header("Shield")]
    public float shieldDuration = 5f;
    private GameObject shieldObject;

    [Header("Projectile")]
    public float projectileSpeed = 40f;

    private CarController car;

    void Awake()
    {
        car = GetComponent<CarController>();
    }

    /// <summary>
    /// Activates the current power-up from the inventory.
    /// Called by PlayerInput when Space is pressed.
    /// </summary>
    public void UseCurrentPowerUp()
    {
        if (InventoryManager.Instance == null) return;
        PowerUpType type = InventoryManager.Instance.UsePowerUp();

        switch (type)
        {
            case PowerUpType.SpeedBoost:
                ActivateSpeedBoost();
                break;
            case PowerUpType.Shield:
                ActivateShield();
                break;
            case PowerUpType.Projectile:
                FireProjectile();
                break;
            case PowerUpType.None:
            default:
                break;
        }
    }

    void ActivateSpeedBoost()
    {
        if (car != null)
            car.ApplySpeedBoost(boostMultiplier, boostDuration);

        // Visual feedback: trail effect (particles)
        StartCoroutine(BoostVisual());
    }

    private System.Collections.IEnumerator BoostVisual()
    {
        // Create simple trailing particles
        GameObject trail = new GameObject("BoostTrail");
        trail.transform.SetParent(transform);
        trail.transform.localPosition = new Vector3(0, 0, -2f);

        ParticleSystem ps = trail.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 0.5f;
        main.startSpeed = 5f;
        main.startSize = 0.5f;
        main.startColor = new Color(1f, 0.5f, 0f, 0.8f); // orange
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 50f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 15f;

        yield return new WaitForSeconds(boostDuration);
        Destroy(trail);
    }

    void ActivateShield()
    {
        if (shieldObject != null) return;

        shieldObject = new GameObject("Shield");
        shieldObject.transform.SetParent(transform);
        shieldObject.transform.localPosition = Vector3.zero;

        ShieldEffect shield = shieldObject.AddComponent<ShieldEffect>();
        shield.duration = shieldDuration;
        shield.owner = gameObject;
    }

    void FireProjectile()
    {
        GameObject proj = new GameObject("Projectile");
        proj.transform.position = transform.position + transform.forward * 3f + Vector3.up * 0.5f;
        proj.transform.rotation = transform.rotation;

        Projectile p = proj.AddComponent<Projectile>();
        p.speed = projectileSpeed;
        p.owner = gameObject;
    }

    /// <summary>
    /// Check if shield is currently active (used by Projectile collision).
    /// </summary>
    public bool HasActiveShield()
    {
        return shieldObject != null;
    }

    /// <summary>
    /// Called by ShieldEffect when it expires.
    /// </summary>
    public void ClearShieldReference()
    {
        shieldObject = null;
    }
}
