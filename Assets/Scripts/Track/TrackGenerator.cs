using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Procedurally generates an oval race track from Unity primitives.
/// Creates the ground, track surface, barriers, decorations, start line,
/// waypoints for AI, and checkpoint triggers.
/// Runs in Awake() so everything is ready before Start().
/// </summary>
public class TrackGenerator : MonoBehaviour
{
    [Header("Track Dimensions")]
    public float trackLength = 200f;        // straight section length
    public float trackWidth = 20f;          // width of the road
    public float curveRadius = 50f;         // radius of the curved ends
    public int curveSegments = 16;          // segments per curve

    [Header("References (auto-created)")]
    public List<Transform> waypoints = new List<Transform>();
    public List<Transform> checkpointTransforms = new List<Transform>();
    public List<Vector3> itemSpawnPositions = new List<Vector3>();
    public List<Vector3> powerUpSpawnPositions = new List<Vector3>();

    // Materials
    private Material groundMat;
    private Material trackMat;
    private Material barrierMat;
    private Material startLineMat;
    private Material decorMat1;
    private Material decorMat2;
    private Material decorMat3;

    // Parent objects for organization
    private Transform trackParent;
    private Transform waypointParent;
    private Transform checkpointParent;
    private Transform decorParent;

    void Awake()
    {
        CreateMaterials();
        CreateParents();
        GenerateTrack();
        GenerateBarriers();
        GenerateDecorations();
        GenerateStartLine();
        GenerateWaypoints();
        GenerateCheckpoints();
        GenerateItemPositions();
        SetupCamera();
    }

    void CreateMaterials()
    {
        Shader std = Shader.Find("Standard");

        groundMat = new Material(std);
        groundMat.color = new Color(0.3f, 0.6f, 0.2f); // grass green

        trackMat = new Material(std);
        trackMat.color = new Color(0.25f, 0.25f, 0.28f); // dark asphalt

        barrierMat = new Material(std);
        barrierMat.color = new Color(0.9f, 0.15f, 0.15f); // red

        startLineMat = new Material(std);
        startLineMat.color = Color.white;

        decorMat1 = new Material(std);
        decorMat1.color = new Color(0.2f, 0.4f, 0.9f); // blue
        decorMat1.SetFloat("_Metallic", 0.5f);

        decorMat2 = new Material(std);
        decorMat2.color = new Color(0.9f, 0.7f, 0.1f); // yellow
        decorMat2.SetFloat("_Metallic", 0.3f);

        decorMat3 = new Material(std);
        decorMat3.color = new Color(0.5f, 0.1f, 0.7f); // purple
        decorMat3.SetFloat("_Metallic", 0.6f);
    }

    void CreateParents()
    {
        trackParent = new GameObject("Track").transform;
        waypointParent = new GameObject("Waypoints").transform;
        checkpointParent = new GameObject("Checkpoints").transform;
        decorParent = new GameObject("Decorations").transform;
    }

    void GenerateTrack()
    {
        // Ground plane
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(60f, 1f, 60f);
        ground.GetComponent<MeshRenderer>().material = groundMat;
        ground.transform.SetParent(trackParent);

        // ── Straight sections ──
        // Top straight (along X at +Z)
        CreateTrackSegment(
            new Vector3(0f, 0.05f, curveRadius),
            new Vector3(trackLength, 0.3f, trackWidth),
            trackParent, "StraightTop"
        );

        // Bottom straight (along X at -Z)
        CreateTrackSegment(
            new Vector3(0f, 0.05f, -curveRadius),
            new Vector3(trackLength, 0.3f, trackWidth),
            trackParent, "StraightBottom"
        );

        // ── Curved sections (made of segments) ──
        // Right curve (at +X)
        CreateCurve(new Vector3(trackLength / 2f, 0.05f, 0f), 0f, 180f, trackParent, "CurveRight");
        // Left curve (at -X)
        CreateCurve(new Vector3(-trackLength / 2f, 0.05f, 0f), 180f, 360f, trackParent, "CurveLeft");
    }

    void CreateTrackSegment(Vector3 position, Vector3 scale, Transform parent, string name)
    {
        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = name;
        segment.transform.position = position;
        segment.transform.localScale = scale;
        segment.GetComponent<MeshRenderer>().material = trackMat;
        segment.transform.SetParent(parent);
    }

    void CreateCurve(Vector3 center, float startAngle, float endAngle, Transform parent, string name)
    {
        float angleStep = (endAngle - startAngle) / curveSegments;

        for (int i = 0; i < curveSegments; i++)
        {
            float angle = (startAngle + angleStep * i + angleStep * 0.5f) * Mathf.Deg2Rad;

            Vector3 pos = center + new Vector3(
                Mathf.Cos(angle) * 0f,
                0f,
                Mathf.Sin(angle) * curveRadius
            );

            // Position each segment along the curve
            float midAngle = startAngle + angleStep * (i + 0.5f);
            float rad = midAngle * Mathf.Deg2Rad;

            Vector3 segPos = center + new Vector3(0f, 0f, Mathf.Sin(rad) * curveRadius);
            segPos.x = center.x;
            segPos.y = 0.05f;

            // Actually compute position on the arc
            segPos = center + new Vector3(
                Mathf.Sin(rad) * 0f,
                0.05f,
                Mathf.Cos(rad) * curveRadius
            );

            // Simpler approach: place cubes in an arc
            float a = (startAngle + angleStep * i) * Mathf.Deg2Rad;
            float a2 = (startAngle + angleStep * (i + 1)) * Mathf.Deg2Rad;

            Vector3 p1 = center + new Vector3(0, 0.05f, 0) +
                          new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * curveRadius;
            Vector3 p2 = center + new Vector3(0, 0.05f, 0) +
                          new Vector3(Mathf.Cos(a2), 0, Mathf.Sin(a2)) * curveRadius;

            Vector3 mid = (p1 + p2) / 2f;
            float segLength = Vector3.Distance(p1, p2);
            float segAngle = Mathf.Atan2(p2.z - p1.z, p2.x - p1.x) * Mathf.Rad2Deg;

            GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seg.name = name + "_" + i;
            seg.transform.position = mid;
            seg.transform.localScale = new Vector3(segLength + 1f, 0.3f, trackWidth);
            seg.transform.rotation = Quaternion.Euler(0, -segAngle + 90f, 0);
            seg.GetComponent<MeshRenderer>().material = trackMat;
            seg.transform.SetParent(parent);
        }
    }

    void GenerateBarriers()
    {
        float barrierHeight = 1.5f;
        float barrierWidth = 1f;
        float innerR = curveRadius - trackWidth / 2f - barrierWidth / 2f;
        float outerR = curveRadius + trackWidth / 2f + barrierWidth / 2f;
        float halfLen = trackLength / 2f;

        // ── Straight barriers ──
        // Top-outer
        CreateBarrier(new Vector3(0, barrierHeight / 2f, curveRadius + trackWidth / 2f + barrierWidth / 2f),
                      new Vector3(trackLength + 2f, barrierHeight, barrierWidth), 0f, "BarrierTopOuter");
        // Top-inner
        CreateBarrier(new Vector3(0, barrierHeight / 2f, curveRadius - trackWidth / 2f - barrierWidth / 2f),
                      new Vector3(trackLength + 2f, barrierHeight, barrierWidth), 0f, "BarrierTopInner");
        // Bottom-outer
        CreateBarrier(new Vector3(0, barrierHeight / 2f, -curveRadius - trackWidth / 2f - barrierWidth / 2f),
                      new Vector3(trackLength + 2f, barrierHeight, barrierWidth), 0f, "BarrierBottomOuter");
        // Bottom-inner
        CreateBarrier(new Vector3(0, barrierHeight / 2f, -curveRadius + trackWidth / 2f + barrierWidth / 2f),
                      new Vector3(trackLength + 2f, barrierHeight, barrierWidth), 0f, "BarrierBottomInner");

        // ── Curved barriers ──
        for (int i = 0; i < curveSegments * 2; i++)
        {
            float angle = (i / (float)(curveSegments * 2)) * Mathf.PI;

            // Right curve barriers
            CreateCurvedBarrier(new Vector3(halfLen, 0, 0), angle, innerR, outerR, barrierHeight, barrierWidth, "R");
            // Left curve barriers
            CreateCurvedBarrier(new Vector3(-halfLen, 0, 0), angle + Mathf.PI, innerR, outerR, barrierHeight, barrierWidth, "L");
        }
    }

    void CreateBarrier(Vector3 pos, Vector3 scale, float yRot, string name)
    {
        GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrier.name = name;
        barrier.transform.position = pos;
        barrier.transform.localScale = scale;
        barrier.transform.rotation = Quaternion.Euler(0, yRot, 0);
        barrier.GetComponent<MeshRenderer>().material = barrierMat;
        barrier.transform.SetParent(trackParent);
    }

    void CreateCurvedBarrier(Vector3 center, float angle, float innerR, float outerR, float height, float width, string prefix)
    {
        // Outer barrier
        Vector3 outerPos = center + new Vector3(Mathf.Cos(angle) * outerR, height / 2f, Mathf.Sin(angle) * outerR);
        GameObject outer = GameObject.CreatePrimitive(PrimitiveType.Cube);
        outer.name = prefix + "CurveOuter";
        outer.transform.position = outerPos;
        outer.transform.localScale = new Vector3(width, height, 4f);
        outer.transform.rotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg + 90f, 0);
        outer.GetComponent<MeshRenderer>().material = barrierMat;
        outer.transform.SetParent(trackParent);

        // Inner barrier
        Vector3 innerPos = center + new Vector3(Mathf.Cos(angle) * innerR, height / 2f, Mathf.Sin(angle) * innerR);
        GameObject inner = GameObject.CreatePrimitive(PrimitiveType.Cube);
        inner.name = prefix + "CurveInner";
        inner.transform.position = innerPos;
        inner.transform.localScale = new Vector3(width, height, 4f);
        inner.transform.rotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg + 90f, 0);
        inner.GetComponent<MeshRenderer>().material = barrierMat;
        inner.transform.SetParent(trackParent);
    }

    void GenerateDecorations()
    {
        Material[] mats = { decorMat1, decorMat2, decorMat3 };
        float halfLen = trackLength / 2f;

        // Pillars along the top straight
        for (int i = 0; i < 8; i++)
        {
            float x = -halfLen + (i + 1) * (trackLength / 9f);
            CreatePillar(new Vector3(x, 0, curveRadius + trackWidth / 2f + 5f), mats[i % 3]);
        }

        // Pillars along the bottom straight
        for (int i = 0; i < 8; i++)
        {
            float x = -halfLen + (i + 1) * (trackLength / 9f);
            CreatePillar(new Vector3(x, 0, -curveRadius - trackWidth / 2f - 5f), mats[(i + 1) % 3]);
        }

        // Ramps on the track
        CreateRamp(new Vector3(halfLen * 0.3f, 0.05f, curveRadius), 0f, decorMat2);
        CreateRamp(new Vector3(-halfLen * 0.3f, 0.05f, -curveRadius), 180f, decorMat2);

        // Central decoration (big monument)
        GameObject monument = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        monument.name = "CenterMonument";
        monument.transform.position = new Vector3(0, 5f, 0);
        monument.transform.localScale = new Vector3(8f, 5f, 8f);
        monument.GetComponent<MeshRenderer>().material = decorMat3;
        monument.transform.SetParent(decorParent);

        // Sphere on top
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "MonumentSphere";
        sphere.transform.position = new Vector3(0, 11f, 0);
        sphere.transform.localScale = Vector3.one * 6f;
        sphere.GetComponent<MeshRenderer>().material = decorMat1;
        sphere.transform.SetParent(decorParent);
    }

    void CreatePillar(Vector3 basePos, Material mat)
    {
        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pillar.name = "Pillar";
        pillar.transform.position = basePos + Vector3.up * 4f;
        pillar.transform.localScale = new Vector3(1.5f, 4f, 1.5f);
        pillar.GetComponent<MeshRenderer>().material = mat;
        pillar.transform.SetParent(decorParent);

        // Sphere on top
        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        top.name = "PillarTop";
        top.transform.position = basePos + Vector3.up * 8.5f;
        top.transform.localScale = Vector3.one * 2.5f;
        top.GetComponent<MeshRenderer>().material = mat;
        top.transform.SetParent(decorParent);
    }

    void CreateRamp(Vector3 pos, float yRot, Material mat)
    {
        GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = "Ramp";
        ramp.transform.position = pos + Vector3.up * 0.3f;
        ramp.transform.localScale = new Vector3(8f, 1f, 10f);
        ramp.transform.rotation = Quaternion.Euler(10f, yRot, 0f);
        ramp.GetComponent<MeshRenderer>().material = mat;
        ramp.transform.SetParent(decorParent);
    }

    void GenerateStartLine()
    {
        float halfLen = trackLength / 2f;
        float startX = -halfLen + 20f;

        // Create checkered pattern with alternating cubes
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                GameObject square = GameObject.CreatePrimitive(PrimitiveType.Cube);
                square.name = "StartLine";
                float z = curveRadius - trackWidth / 2f + i * (trackWidth / 10f) + (trackWidth / 20f);
                square.transform.position = new Vector3(startX + j * 1.5f, 0.22f, z);
                square.transform.localScale = new Vector3(1.5f, 0.02f, trackWidth / 10f);
                square.GetComponent<MeshRenderer>().material =
                    (i + j) % 2 == 0 ? startLineMat : trackMat;
                square.transform.SetParent(trackParent);
            }
        }
    }

    void GenerateWaypoints()
    {
        float halfLen = trackLength / 2f;
        int wpIndex = 0;

        // Top straight: left to right
        for (int i = 0; i < 8; i++)
        {
            float x = -halfLen + i * (trackLength / 7f);
            Vector3 pos = new Vector3(x, 1f, curveRadius);
            CreateWaypoint(pos, wpIndex++);
        }

        // Right curve
        for (int i = 0; i <= curveSegments / 2; i++)
        {
            float angle = (float)i / (curveSegments / 2) * Mathf.PI;
            float x = halfLen + Mathf.Cos(angle) * curveRadius;
            float z = Mathf.Sin(angle) * curveRadius;
            CreateWaypoint(new Vector3(x, 1f, z), wpIndex++);
        }

        // Bottom straight: right to left
        for (int i = 0; i < 8; i++)
        {
            float x = halfLen - i * (trackLength / 7f);
            Vector3 pos = new Vector3(x, 1f, -curveRadius);
            CreateWaypoint(pos, wpIndex++);
        }

        // Left curve
        for (int i = 0; i <= curveSegments / 2; i++)
        {
            float angle = Mathf.PI + (float)i / (curveSegments / 2) * Mathf.PI;
            float x = -halfLen + Mathf.Cos(angle) * curveRadius;
            float z = Mathf.Sin(angle) * curveRadius;
            CreateWaypoint(new Vector3(x, 1f, z), wpIndex++);
        }
    }

    void CreateWaypoint(Vector3 pos, int index)
    {
        GameObject wp = new GameObject("Waypoint_" + index);
        wp.transform.position = pos;
        wp.transform.SetParent(waypointParent);
        waypoints.Add(wp.transform);
    }

    void GenerateCheckpoints()
    {
        int cpCount = 4;
        float halfLen = trackLength / 2f;

        // Place checkpoints at 4 positions around the track
        Vector3[] cpPositions = {
            new Vector3(-halfLen + 20f, 2f, curveRadius),       // Start/Finish (top-left)
            new Vector3(halfLen - 20f, 2f, curveRadius),        // Top-right
            new Vector3(halfLen - 20f, 2f, -curveRadius),       // Bottom-right
            new Vector3(-halfLen + 20f, 2f, -curveRadius),      // Bottom-left
        };

        Checkpoint.InitializeCheckpoints(cpCount);

        for (int i = 0; i < cpCount; i++)
        {
            GameObject cp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cp.name = "Checkpoint_" + i;
            cp.transform.position = cpPositions[i];
            cp.transform.localScale = new Vector3(trackWidth, 8f, 2f);
            cp.GetComponent<MeshRenderer>().enabled = false; // invisible
            cp.GetComponent<BoxCollider>().isTrigger = true;

            Checkpoint checkpoint = cp.AddComponent<Checkpoint>();
            checkpoint.checkpointIndex = i;
            checkpoint.isFinishLine = (i == 0);

            cp.transform.SetParent(checkpointParent);
            checkpointTransforms.Add(cp.transform);
        }
    }

    void GenerateItemPositions()
    {
        float halfLen = trackLength / 2f;

        // Coins along the top straight
        for (int i = 0; i < 10; i++)
        {
            float x = -halfLen + 15f + i * (trackLength - 30f) / 9f;
            itemSpawnPositions.Add(new Vector3(x, 2f, curveRadius));
        }

        // Coins along the bottom straight
        for (int i = 0; i < 10; i++)
        {
            float x = halfLen - 15f - i * (trackLength - 30f) / 9f;
            itemSpawnPositions.Add(new Vector3(x, 2f, -curveRadius));
        }

        // Power-up boxes (fewer, spaced out)
        powerUpSpawnPositions.Add(new Vector3(-halfLen + 50f, 1.5f, curveRadius));
        powerUpSpawnPositions.Add(new Vector3(halfLen - 50f, 1.5f, curveRadius));
        powerUpSpawnPositions.Add(new Vector3(-halfLen + 50f, 1.5f, -curveRadius));
        powerUpSpawnPositions.Add(new Vector3(halfLen - 50f, 1.5f, -curveRadius));

        // Power-ups on curves
        powerUpSpawnPositions.Add(new Vector3(halfLen + curveRadius * 0.7f, 1.5f, curveRadius * 0.7f));
        powerUpSpawnPositions.Add(new Vector3(-halfLen - curveRadius * 0.7f, 1.5f, -curveRadius * 0.7f));
    }

    void SetupCamera()
    {
        // Create a follow camera if main camera exists
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            CameraFollow follow = mainCam.gameObject.GetComponent<CameraFollow>();
            if (follow == null)
                mainCam.gameObject.AddComponent<CameraFollow>();
        }
    }

    /// <summary>
    /// Get all waypoints for AI cars.
    /// </summary>
    public List<Transform> GetWaypoints()
    {
        return waypoints;
    }
}
