using UnityEngine;
using System.Collections.Generic;

// Manages race state, spawns cars, tracks positions, detects race completion
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum RaceState { Countdown, Racing, Finished }
    public RaceState raceState = RaceState.Countdown;

    [Header("Race Settings")]
    public int totalLaps = 5;
    public int aiCarCount = 3;
    public float countdownTime = 4f;

    public float raceTimer = 0f;
    public int playerLap = 0;
    public List<AICarController> aiCars = new List<AICarController>();

    private float countdownTimer;
    private TrackGenerator trackGen;
    private bool raceFinished = false;
    private Transform playerTransform;

    private Color[] aiColors = {
        new Color(0.1f, 0.5f, 0.9f),
        new Color(0.9f, 0.6f, 0.1f),
        new Color(0.1f, 0.8f, 0.3f)
    };

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        countdownTimer = countdownTime;
    }

    void Start()
    {
        trackGen = FindFirstObjectByType<TrackGenerator>();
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
                if (countdownTimer <= 0f) raceState = RaceState.Racing;
                break;
            case RaceState.Racing:
                raceTimer += Time.deltaTime;
                UpdatePositions();
                CheckAILapCompletion();
                break;
        }
    }

    // Builds a car from multiple primitives to look like an actual vehicle
    static GameObject BuildCarModel(string name, Color bodyColor)
    {
        GameObject car = new GameObject(name);

        // Main body
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(car.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = new Vector3(2f, 0.6f, 4f);
        body.GetComponent<MeshRenderer>().material = ShaderHelper.CreateMaterial(bodyColor, 0.6f, 0.8f);

        // Cabin / roof
        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Cabin";
        cabin.transform.SetParent(car.transform);
        cabin.transform.localPosition = new Vector3(0f, 0.55f, -0.3f);
        cabin.transform.localScale = new Vector3(1.7f, 0.5f, 2f);
        Material cabinMat = ShaderHelper.CreateMaterial(new Color(0.15f, 0.15f, 0.2f), 0.2f, 0.9f);
        cabin.GetComponent<MeshRenderer>().material = cabinMat;

        // Front hood
        GameObject hood = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hood.name = "Hood";
        hood.transform.SetParent(car.transform);
        hood.transform.localPosition = new Vector3(0f, 0.15f, 1.6f);
        hood.transform.localScale = new Vector3(1.8f, 0.35f, 1.2f);
        hood.GetComponent<MeshRenderer>().material = ShaderHelper.CreateMaterial(bodyColor, 0.6f, 0.8f);

        // Wheels
        Material wheelMat = ShaderHelper.CreateMaterial(new Color(0.15f, 0.15f, 0.15f), 0f, 0.3f);
        float[][] wheelPositions = {
            new float[]{-1.1f, -0.15f, 1.2f},
            new float[]{1.1f, -0.15f, 1.2f},
            new float[]{-1.1f, -0.15f, -1.2f},
            new float[]{1.1f, -0.15f, -1.2f}
        };

        foreach (float[] wp in wheelPositions)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Wheel";
            wheel.transform.SetParent(car.transform);
            wheel.transform.localPosition = new Vector3(wp[0], wp[1], wp[2]);
            wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
            wheel.transform.localScale = new Vector3(0.5f, 0.2f, 0.5f);
            wheel.GetComponent<MeshRenderer>().material = wheelMat;
        }

        // Headlights
        Material lightMat = ShaderHelper.CreateMaterial(new Color(1f, 1f, 0.8f), 0f, 0.9f);
        GameObject hl1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hl1.name = "HeadlightL";
        hl1.transform.SetParent(car.transform);
        hl1.transform.localPosition = new Vector3(-0.6f, 0.1f, 2.15f);
        hl1.transform.localScale = Vector3.one * 0.3f;
        hl1.GetComponent<MeshRenderer>().material = lightMat;

        GameObject hl2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hl2.name = "HeadlightR";
        hl2.transform.SetParent(car.transform);
        hl2.transform.localPosition = new Vector3(0.6f, 0.1f, 2.15f);
        hl2.transform.localScale = Vector3.one * 0.3f;
        hl2.GetComponent<MeshRenderer>().material = lightMat;

        // Taillights
        Material tailMat = ShaderHelper.CreateMaterial(new Color(0.9f, 0.1f, 0.1f), 0f, 0.7f);
        GameObject tl1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tl1.name = "TaillightL";
        tl1.transform.SetParent(car.transform);
        tl1.transform.localPosition = new Vector3(-0.7f, 0.1f, -2.05f);
        tl1.transform.localScale = Vector3.one * 0.25f;
        tl1.GetComponent<MeshRenderer>().material = tailMat;

        GameObject tl2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tl2.name = "TaillightR";
        tl2.transform.SetParent(car.transform);
        tl2.transform.localPosition = new Vector3(0.7f, 0.1f, -2.05f);
        tl2.transform.localScale = Vector3.one * 0.25f;
        tl2.GetComponent<MeshRenderer>().material = tailMat;

        // Remove all child colliders — only parent BoxCollider should handle physics
        foreach (Collider c in car.GetComponentsInChildren<Collider>())
            Object.Destroy(c);

        return car;
    }

    void SpawnPlayerCar()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null) return;

        float halfLen = 90f;
        float curveR = 55f;

        GameObject car = BuildCarModel("PlayerCar", new Color(0.85f, 0.1f, 0.15f));
        car.tag = "Player";
        car.transform.position = new Vector3(-halfLen + 15f, 1f, curveR);
        car.transform.rotation = Quaternion.Euler(0, 90f, 0);

        // Add box collider to parent for physics
        BoxCollider bc = car.AddComponent<BoxCollider>();
        bc.size = new Vector3(2f, 1f, 4f);
        bc.center = new Vector3(0f, 0.1f, 0f);

        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.mass = 1200f;
        car.AddComponent<CarController>();
        car.AddComponent<PlayerInputHandler>();
        car.AddComponent<WeaponManager>();
        car.AddComponent<InventoryManager>();
        car.AddComponent<InventoryUI>();
    }

    void SpawnAICars()
    {
        if (trackGen == null) return;
        float halfLen = 90f;
        float curveR = 55f;

        for (int i = 0; i < aiCarCount; i++)
        {
            Color color = aiColors[i % aiColors.Length];
            GameObject ai = BuildCarModel("AICar_" + (i + 1), color);
            // Stagger positions: spread apart in X and Z to avoid piling at start
            ai.transform.position = new Vector3(-halfLen + 20f + (i + 1) * 8f, 1f, curveR - 5f * (i + 1));
            ai.transform.rotation = Quaternion.Euler(0, 90f, 0);

            BoxCollider bc = ai.AddComponent<BoxCollider>();
            bc.size = new Vector3(2f, 1f, 4f);
            bc.center = new Vector3(0f, 0.1f, 0f);

            Rigidbody rb = ai.AddComponent<Rigidbody>();
            rb.mass = 1200f;

            CarController cc = ai.AddComponent<CarController>();
            cc.maxSpeed = 32f + i * 3f;

            AICarController aiCtrl = ai.AddComponent<AICarController>();
            aiCtrl.normalSpeed = 28f + i * 3f;
            aiCtrl.aggressiveSpeed = 34f + i * 3f;
            aiCtrl.SetWaypoints(trackGen.GetWaypoints());

            ai.AddComponent<AIDetection>();
            aiCars.Add(aiCtrl);
        }
    }

    void UpdatePositions()
    {
        if (trackGen == null || trackGen.waypoints.Count == 0) return;
        int wpCount = trackGen.waypoints.Count;

        // Cache player reference
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        int playerWP = 0;
        if (playerTransform != null)
        {
            float minDist = float.MaxValue;
            for (int i = 0; i < wpCount; i++)
            {
                float d = Vector3.Distance(playerTransform.position, trackGen.waypoints[i].position);
                if (d < minDist) { minDist = d; playerWP = i; }
            }
        }
        int playerProgress = playerLap * wpCount + playerWP;

        // Compare with each AI car's progress
        int pos = 1;
        foreach (AICarController ai in aiCars)
        {
            int aiProgress = ai.currentLap * wpCount + ai.currentWaypointIndex;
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
                FinishRace(false);
                return;
            }
        }
    }

    public void OnPlayerLapComplete()
    {
        playerLap++;
        if (playerLap >= totalLaps && !raceFinished)
            FinishRace(true);
    }

    void FinishRace(bool playerWon)
    {
        raceFinished = true;
        raceState = RaceState.Finished;

        UIManager ui = FindFirstObjectByType<UIManager>();
        if (ui != null)
        {
            int pos = playerWon ? 1 : (InventoryManager.Instance != null ? InventoryManager.Instance.racePosition : 4);
            int coins = InventoryManager.Instance != null ? InventoryManager.Instance.coinCount : 0;
            ui.ShowResults(pos, raceTimer, coins);
        }
    }

    public void RestartRace()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public float GetCountdownValue() { return countdownTimer; }
}
