using UnityEngine;

// Manages using the player's current power-up (boost, shield, projectile)
public class WeaponManager : MonoBehaviour
{
    public float boostMultiplier = 2f;
    public float boostDuration = 3f;
    public float shieldDuration = 5f;
    public float projectileSpeed = 40f;

    private CarController car;
    private GameObject shieldObject;

    void Awake() { car = GetComponent<CarController>(); }

    // Activates the current power-up from inventory
    public void UseCurrentPowerUp()
    {
        if (InventoryManager.Instance == null) return;
        PowerUpType type = InventoryManager.Instance.UsePowerUp();

        switch (type)
        {
            case PowerUpType.SpeedBoost: ActivateSpeedBoost(); break;
            case PowerUpType.Shield: ActivateShield(); break;
            case PowerUpType.Projectile: FireProjectile(); break;
        }
    }

    void ActivateSpeedBoost()
    {
        if (car != null) car.ApplySpeedBoost(boostMultiplier, boostDuration);
        StartCoroutine(BoostVisual());
    }

    private System.Collections.IEnumerator BoostVisual()
    {
        GameObject trail = new GameObject("BoostTrail");
        trail.transform.SetParent(transform);
        trail.transform.localPosition = new Vector3(0, 0, -2f);

        ParticleSystem ps = trail.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 0.5f;
        main.startSpeed = 5f;
        main.startSize = 0.5f;
        main.startColor = new Color(1f, 0.5f, 0f, 0.8f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 50f;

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

    public bool HasActiveShield() { return shieldObject != null; }

    public void ClearShieldReference() { shieldObject = null; }
}
