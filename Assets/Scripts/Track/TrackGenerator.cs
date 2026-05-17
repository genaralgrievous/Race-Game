using UnityEngine;
using System.Collections.Generic;

// Generates a continuous oval track optimized for performance
public class TrackGenerator : MonoBehaviour
{
    [Header("Track Dimensions")]
    public float straightLength = 180f;
    public float curveRadius = 55f;
    public float trackWidth = 22f;
    public int totalSegments = 60;

    public List<Transform> waypoints = new List<Transform>();
    public List<Transform> checkpointTransforms = new List<Transform>();
    public List<Vector3> itemSpawnPositions = new List<Vector3>();
    public List<Vector3> powerUpSpawnPositions = new List<Vector3>();
    public List<Vector3> trackPath = new List<Vector3>();

    private Material groundMat, trackMat, barrierMat, startLineMat;
    private Material treeTrunkMat, treeLeafMat, bushMat, rockMat;
    private Transform trackParent, waypointParent, checkpointParent, envParent;

    void Awake()
    {
        CreateMaterials();
        trackParent = new GameObject("Track").transform;
        waypointParent = new GameObject("Waypoints").transform;
        checkpointParent = new GameObject("Checkpoints").transform;
        envParent = new GameObject("Environment").transform;

        BuildTrackPath();
        GenerateGround();
        GenerateRoadFromPath();
        GenerateBarriersFromPath();
        GenerateStartLine();
        GenerateEnvironment();
        GenerateWaypointsFromPath();
        GenerateCheckpoints();
        GenerateItemPositions();
        SetupCamera();
    }

    void CreateMaterials()
    {
        groundMat = ShaderHelper.CreateMaterial(new Color(0.35f, 0.55f, 0.2f));
        trackMat = ShaderHelper.CreateMaterial(new Color(0.22f, 0.22f, 0.25f));
        barrierMat = ShaderHelper.CreateMaterial(new Color(0.7f, 0.7f, 0.7f), 0.3f);
        startLineMat = ShaderHelper.CreateMaterial(Color.white);
        treeTrunkMat = ShaderHelper.CreateMaterial(new Color(0.45f, 0.3f, 0.15f));
        treeLeafMat = ShaderHelper.CreateMaterial(new Color(0.15f, 0.5f, 0.12f));
        bushMat = ShaderHelper.CreateMaterial(new Color(0.2f, 0.45f, 0.15f));
        rockMat = ShaderHelper.CreateMaterial(new Color(0.5f, 0.48f, 0.45f));
    }

    // Builds path points along the oval (two straights + two semicircles)
    void BuildTrackPath()
    {
        trackPath.Clear();
        float halfLen = straightLength / 2f;
        float straightTotal = straightLength * 2f;
        float curveTotal = 2f * Mathf.PI * curveRadius;
        float perimeter = straightTotal + curveTotal;

        for (int i = 0; i < totalSegments; i++)
        {
            float t = (float)i / totalSegments * perimeter;
            trackPath.Add(GetPointOnOval(t, halfLen));
        }
    }

    Vector3 GetPointOnOval(float dist, float halfLen)
    {
        float sLen = straightLength;
        float cLen = Mathf.PI * curveRadius;

        if (dist < sLen)
            return new Vector3(Mathf.Lerp(-halfLen, halfLen, dist / sLen), 0f, curveRadius);
        dist -= sLen;

        if (dist < cLen)
        {
            float angle = (dist / cLen) * Mathf.PI;
            return new Vector3(halfLen + Mathf.Sin(angle) * curveRadius, 0f, Mathf.Cos(angle) * curveRadius);
        }
        dist -= cLen;

        if (dist < sLen)
            return new Vector3(Mathf.Lerp(halfLen, -halfLen, dist / sLen), 0f, -curveRadius);
        dist -= sLen;

        float a2 = (dist / cLen) * Mathf.PI;
        return new Vector3(-halfLen - Mathf.Sin(a2) * curveRadius, 0f, -Mathf.Cos(a2) * curveRadius);
    }

    void GenerateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, -0.08f, 0f);
        ground.transform.localScale = new Vector3(80f, 1f, 80f);
        ground.GetComponent<MeshRenderer>().material = groundMat;
        ground.transform.SetParent(trackParent);
    }

    // Road segments between consecutive path points
    void GenerateRoadFromPath()
    {
        for (int i = 0; i < trackPath.Count; i++)
        {
            Vector3 p1 = trackPath[i];
            Vector3 p2 = trackPath[(i + 1) % trackPath.Count];
            Vector3 mid = (p1 + p2) / 2f;
            float segLen = Vector3.Distance(p1, p2) + 2f;
            float angle = Mathf.Atan2(p2.x - p1.x, p2.z - p1.z) * Mathf.Rad2Deg;

            GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seg.name = "Road";
            seg.transform.position = new Vector3(mid.x, 0f, mid.z);
            seg.transform.localScale = new Vector3(trackWidth, 0.15f, segLen);
            seg.transform.rotation = Quaternion.Euler(0, angle, 0);
            seg.GetComponent<MeshRenderer>().material = trackMat;
            seg.transform.SetParent(trackParent);
        }
    }

    // Continuous barrier walls with generous overlap — no gaps
    void GenerateBarriersFromPath()
    {
        float hw = trackWidth / 2f + 0.5f;
        float bHeight = 2f;

        for (int i = 0; i < trackPath.Count; i++)
        {
            Vector3 p1 = trackPath[i];
            Vector3 p2 = trackPath[(i + 1) % trackPath.Count];
            Vector3 dir = (p2 - p1).normalized;
            Vector3 right = new Vector3(dir.z, 0, -dir.x);
            Vector3 mid = (p1 + p2) / 2f;
            float segLen = Vector3.Distance(p1, p2) + 3f;
            float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

            // Outer barrier
            PlaceBarrier(mid + right * hw + Vector3.up * bHeight / 2f, new Vector3(1f, bHeight, segLen), angle);
            // Inner barrier
            PlaceBarrier(mid - right * hw + Vector3.up * bHeight / 2f, new Vector3(1f, bHeight, segLen), angle);
        }
    }

    void PlaceBarrier(Vector3 pos, Vector3 scale, float yRot)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = "Barrier";
        b.transform.position = pos;
        b.transform.localScale = scale;
        b.transform.rotation = Quaternion.Euler(0, yRot, 0);
        b.GetComponent<MeshRenderer>().material = barrierMat;
        b.isStatic = true;
        b.transform.SetParent(trackParent);
    }

    void GenerateStartLine()
    {
        float halfLen = straightLength / 2f;
        float startX = -halfLen + 20f;

        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                GameObject sq = GameObject.CreatePrimitive(PrimitiveType.Cube);
                sq.name = "StartLine";
                float z = curveRadius - trackWidth / 2f + i * (trackWidth / 8f) + (trackWidth / 16f);
                sq.transform.position = new Vector3(startX + j * 1.5f, 0.12f, z);
                sq.transform.localScale = new Vector3(1.5f, 0.02f, trackWidth / 8f);
                sq.GetComponent<MeshRenderer>().material = (i + j) % 2 == 0 ? startLineMat : trackMat;
                // Remove collider — start line is visual only
                Object.Destroy(sq.GetComponent<Collider>());
                sq.transform.SetParent(trackParent);
            }
        }
    }

    void GenerateEnvironment()
    {
        float halfLen = straightLength / 2f;
        float outerEdge = curveRadius + trackWidth / 2f + 8f;
        Random.InitState(42);

        // Fewer trees for performance (15 outside each side + 8 inside)
        for (int i = 0; i < 15; i++)
        {
            float x = Random.Range(-halfLen - 20f, halfLen + 20f);
            float z = Random.Range(10f, 40f);
            CreateTree(new Vector3(x, 0, outerEdge + z));
            CreateTree(new Vector3(x + Random.Range(-10f, 10f), 0, -outerEdge - z));
        }

        for (int i = 0; i < 8; i++)
        {
            float x = Random.Range(-halfLen + 25f, halfLen - 25f);
            float z = Random.Range(-curveRadius + trackWidth / 2f + 12f, curveRadius - trackWidth / 2f - 12f);
            CreateTree(new Vector3(x, 0, z));
        }

        for (int i = 0; i < 12; i++)
        {
            float x = Random.Range(-halfLen - 20f, halfLen + 20f);
            float z = Random.Range(-outerEdge - 30f, outerEdge + 30f);
            if (!IsOffTrack(x, z)) continue;
            CreateBush(new Vector3(x, 0, z));
        }

        for (int i = 0; i < 6; i++)
        {
            float x = Random.Range(-halfLen - 10f, halfLen + 10f);
            float z = Random.Range(-outerEdge - 15f, outerEdge + 15f);
            if (!IsOffTrack(x, z)) continue;
            CreateRock(new Vector3(x, 0, z));
        }
    }

    bool IsOffTrack(float x, float z)
    {
        float hw = trackWidth / 2f + 6f;
        if (Mathf.Abs(z - curveRadius) < hw && Mathf.Abs(x) < straightLength / 2f) return false;
        if (Mathf.Abs(z + curveRadius) < hw && Mathf.Abs(x) < straightLength / 2f) return false;
        return true;
    }

    // Decorative objects: colliders removed for performance
    void CreateTree(Vector3 pos)
    {
        float h = Random.Range(5f, 9f);
        float r = Random.Range(0.3f, 0.5f);
        float cr = Random.Range(2f, 3.5f);

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.position = pos + Vector3.up * h / 2f;
        trunk.transform.localScale = new Vector3(r, h / 2f, r);
        trunk.GetComponent<MeshRenderer>().material = treeTrunkMat;
        Object.Destroy(trunk.GetComponent<Collider>());
        trunk.isStatic = true;
        trunk.transform.SetParent(envParent);

        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        canopy.name = "Canopy";
        canopy.transform.position = pos + Vector3.up * (h + cr * 0.4f);
        canopy.transform.localScale = Vector3.one * cr * 2f;
        canopy.GetComponent<MeshRenderer>().material = treeLeafMat;
        Object.Destroy(canopy.GetComponent<Collider>());
        canopy.isStatic = true;
        canopy.transform.SetParent(envParent);
    }

    void CreateBush(Vector3 pos)
    {
        float s = Random.Range(1f, 2.5f);
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        b.name = "Bush";
        b.transform.position = pos + Vector3.up * s * 0.3f;
        b.transform.localScale = new Vector3(s, s * 0.6f, s);
        b.GetComponent<MeshRenderer>().material = bushMat;
        Object.Destroy(b.GetComponent<Collider>());
        b.isStatic = true;
        b.transform.SetParent(envParent);
    }

    void CreateRock(Vector3 pos)
    {
        float s = Random.Range(0.5f, 1.5f);
        GameObject r = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        r.name = "Rock";
        r.transform.position = pos + Vector3.up * s * 0.2f;
        r.transform.localScale = new Vector3(s * 1.3f, s * 0.5f, s);
        r.GetComponent<MeshRenderer>().material = rockMat;
        Object.Destroy(r.GetComponent<Collider>());
        r.isStatic = true;
        r.transform.SetParent(envParent);
    }

    void GenerateWaypointsFromPath()
    {
        int step = Mathf.Max(1, trackPath.Count / 24);
        for (int i = 0; i < trackPath.Count; i += step)
        {
            GameObject wp = new GameObject("Waypoint_" + waypoints.Count);
            wp.transform.position = trackPath[i] + Vector3.up * 0.5f;
            wp.transform.SetParent(waypointParent);
            waypoints.Add(wp.transform);
        }
    }

    void GenerateCheckpoints()
    {
        float halfLen = straightLength / 2f;

        Vector3[] cpPositions = {
            new Vector3(-halfLen + 20f, 2f, curveRadius),
            new Vector3(halfLen - 20f, 2f, curveRadius),
            new Vector3(halfLen - 20f, 2f, -curveRadius),
            new Vector3(-halfLen + 20f, 2f, -curveRadius),
        };

        Checkpoint.InitializeCheckpoints(4);

        for (int i = 0; i < 4; i++)
        {
            GameObject cp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cp.name = "Checkpoint_" + i;
            cp.transform.position = cpPositions[i];
            cp.transform.localScale = new Vector3(trackWidth, 8f, 2f);
            cp.GetComponent<MeshRenderer>().enabled = false;
            cp.GetComponent<BoxCollider>().isTrigger = true;

            Checkpoint c = cp.AddComponent<Checkpoint>();
            c.checkpointIndex = i;
            c.isFinishLine = (i == 0);
            cp.transform.SetParent(checkpointParent);
            checkpointTransforms.Add(cp.transform);
        }
    }

    void GenerateItemPositions()
    {
        float halfLen = straightLength / 2f;

        for (int i = 0; i < 8; i++)
        {
            float x = -halfLen + 15f + i * (straightLength - 30f) / 7f;
            itemSpawnPositions.Add(new Vector3(x, 1.5f, curveRadius));
            itemSpawnPositions.Add(new Vector3(-x, 1.5f, -curveRadius));
        }

        powerUpSpawnPositions.Add(new Vector3(-halfLen + 50f, 1.2f, curveRadius));
        powerUpSpawnPositions.Add(new Vector3(halfLen - 50f, 1.2f, curveRadius));
        powerUpSpawnPositions.Add(new Vector3(-halfLen + 50f, 1.2f, -curveRadius));
        powerUpSpawnPositions.Add(new Vector3(halfLen - 50f, 1.2f, -curveRadius));
        powerUpSpawnPositions.Add(new Vector3(halfLen + curveRadius * 0.7f, 1.2f, curveRadius * 0.7f));
        powerUpSpawnPositions.Add(new Vector3(-halfLen - curveRadius * 0.7f, 1.2f, -curveRadius * 0.7f));
    }

    void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<CameraFollow>() == null)
            cam.gameObject.AddComponent<CameraFollow>();
    }

    public List<Transform> GetWaypoints() { return waypoints; }
}
