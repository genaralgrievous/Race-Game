using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages race state: Countdown, Racing, Finished.
/// Spawns AI cars, tracks positions, detects race completion.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum RaceState { Countdown, Racing, Finished }
    public RaceState raceState = RaceState.Countdown;

    [Header("Race Settings")]
    public int totalLaps = 5;
    public int aiCarCount = 3;
    public float countdownTime = 4f;

    [Header("Runtime")]
    public float raceTimer = 0f;
    public int playerLap = 0;
    public List<AICarController> aiCars = new List<AICarController>();

    private float countdownTimer;
    private TrackGenerator trackGen;
    private bool raceFinished = false;

    // Colors for AI cars
    private Color[] aiColors = {
        new Color(0.1f, 0.5f, 0.9f),   // blue
        new Color(0.9f, 0.4f, 0.1f),   // orange
        new Color(0.1f, 0.8f, 0.3f)    // green
    };

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        countdownTimer = countdownTime;
    }

    void Start()
    {
        trackGen = FindObjectOfType<TrackGenerator>();
        SpawnPlayerCar();
        SpawnAICars();

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.totalLaps = totalLaps;

        raceState = RaceState.Countdown;
    }

    void Update()
    {
        switch (raceState)
        {
            case RaceState.Countdown:
                countdownTimer -= Time.deltaTime;
                if (countdownTimer <= 0f)
                {
                    raceState = RaceState.Racing;
                }
                break;

            case RaceState.Racing:
                raceTimer += Time.deltaTime;
                UpdatePositions();
                CheckAILapCompletion();
                break;

            case RaceState.Finished:
                break;
        }
    }

    void SpawnPlayerCar()
    {
        // Check if player already exists
        if (GameObject.FindGameObjectWithTag("Player") != null) return;

        float halfLen = 100f; // trackLength/2
        float curveR = 50f;

        GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.name = "PlayerCar";
        car.tag = "Player";
        car.transform.position = new Vector3(-halfLen + 15f, 1.5f, curveR);
        car.transform.localScale = new Vector3(2f, 1f, 4f);
        car.transform.rotation = Quaternion.Euler(0, 90f, 0);

        // Material
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.9f, 0.1f, 0.2f); // red player car
        mat.SetFloat("_Metallic", 0.7f);
        mat.SetFloat("_Glossiness", 0.8f);
        car.GetComponent<MeshRenderer>().material = mat;

        // Components
        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.mass = 1200f;
        car.AddComponent<CarController>();
        car.AddComponent<PlayerInput>();
        car.AddComponent<WeaponManager>();

        // Inventory
        car.AddComponent<InventoryManager>();
        car.AddComponent<InventoryUI>();
    }

    void SpawnAICars()
    {
        if (trackGen == null) return;

        float halfLen = 100f;
        float curveR = 50f;

        for (int i = 0; i < aiCarCount; i++)
        {
            GameObject ai = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ai.name = "AICar_" + (i + 1);
            ai.transform.position = new Vector3(-halfLen + 15f + (i + 1) * 6f, 1.5f, curveR - 4f - i * 3f);
            ai.transform.localScale = new Vector3(2f, 1f, 4f);
            ai.transform.rotation = Quaternion.Euler(0, 90f, 0);

            // Material
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = aiColors[i % aiColors.Length];
            mat.SetFloat("_Metallic", 0.6f);
            mat.SetFloat("_Glossiness", 0.7f);
            ai.GetComponent<MeshRenderer>().material = mat;

            // Physics
            Rigidbody rb = ai.AddComponent<Rigidbody>();
            rb.mass = 1200f;

            // AI components
            CarController cc = ai.AddComponent<CarController>();
            cc.maxSpeed = 18f + i * 2f; // varied difficulty

            AICarController aiCtrl = ai.AddComponent<AICarController>();
            aiCtrl.normalSpeed = 16f + i * 2f;
            aiCtrl.aggressiveSpeed = 22f + i * 2f;
            aiCtrl.SetWaypoints(trackGen.GetWaypoints());

            ai.AddComponent<AIDetection>();

            aiCars.Add(aiCtrl);
        }
    }

    void UpdatePositions()
    {
        // Simple position tracking based on laps + checkpoints
        int playerProgress = playerLap * 100;
        int pos = 1;

        foreach (AICarController ai in aiCars)
        {
            int aiProgress = ai.currentLap * 100;
            if (aiProgress > playerProgress) pos++;
        }

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.SetPosition(pos);
    }

    void CheckAILapCompletion()
    {
        foreach (AICarController ai in aiCars)
        {
            if (ai.currentLap >= totalLaps && !raceFinished)
            {
                // AI finished first
                FinishRace(false);
                return;
            }
        }
    }

    public void OnPlayerLapComplete()
    {
        playerLap++;
        if (playerLap >= totalLaps && !raceFinished)
        {
            FinishRace(true);
        }
    }

    void FinishRace(bool playerWon)
    {
        raceFinished = true;
        raceState = RaceState.Finished;

        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            int pos = playerWon ? 1 : InventoryManager.Instance != null ? InventoryManager.Instance.racePosition : 4;
            int coins = InventoryManager.Instance != null ? InventoryManager.Instance.coinCount : 0;
            ui.ShowResults(pos, raceTimer, coins);
        }
    }

    public void RestartRace()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public float GetCountdownValue()
    {
        return countdownTimer;
    }
}
