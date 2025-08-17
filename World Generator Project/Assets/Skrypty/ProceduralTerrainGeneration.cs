using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum BiomeType
{
    TropicalForest,
    Savanna,
    Desert,
    TemperateForest,
    Grassland,
    SemiDesert,
    Tundra,
    ArcticDesert
}

public class ProceduralTerrain : MonoBehaviour
{
    [Header("Obiekt centralny")]
    public Transform centerObject;

    [SerializeField] private Transform player;
    [SerializeField] private float colliderDistance = 150f;
    [SerializeField] private float colliderCheckInterval = 1f;

    private Dictionary<GameObject, Mesh> chunkColliders = new();

    [Header("Rozmiar jednego chunka")]
    public int chunkSize = 100;

    [Header("Ustawienia generowania")]
    public int chunksPerFrame = 5;

    [Header("Ilość chunków")]
    public int chunksX = 5;
    public int chunksZ = 5;

    [Header("Ustawienia terenu")]
    public float heightMultiplier = 10f;
    public float noiseScale = 20f;

    [Header("Ustawienia biomów")]
    public float temperatureScale = 50f;
    public float moistureScale = 50f;

    public Material terrainMaterial;

    // Losowe przesunięcie
    private float noiseOffsetX;
    private float noiseOffsetZ;
    private float tempOffsetX;
    private float tempOffsetZ;
    private float moistOffsetX;
    private float moistOffsetZ;

    [Header("Obiekty do dekoracji")]
    // public TreePoolManager treePoolManager;

    public bool generateTrees = true;
    public GameObject treePrefab;
    public GameObject steppeTreePrefab;
    public float treeSpawnChance = 0.02f;

    public bool generateRocks = true;
    public GameObject rockPrefab;
    public float rockSpawnChance = 0.01f;

    [Header("Grań (grzbiety skalne)")]
    public GameObject ridgePrefab;
    public float ridgeSpawnChance = 0.2f; // szansa na grzbiet w wysokim punkcie śnieżnego biomu
    public float ridgeMinHeight = 0.8f;   // minimalna znormalizowana wysokość (0–1), od której mogą się pojawiać

    [Header("Skalowanie kamieni")]
    public float rockMinScale = 0.6f;
    public float rockMaxScale = 1.8f;

    [Header("Pogoda")]
    public GameObject snowPrefab;

    void Start()
    {
        chunksX = PlayerPrefs.GetInt("ChunksX", chunksX);
        chunksZ = PlayerPrefs.GetInt("ChunksZ", chunksZ);
        generateTrees = PlayerPrefs.GetInt("GenerateTrees", 1) == 1;
        generateRocks = PlayerPrefs.GetInt("GenerateRocks", 1) == 1;
        heightMultiplier = PlayerPrefs.GetFloat("HeightMultiplier", heightMultiplier);
        noiseScale = PlayerPrefs.GetFloat("NoiseScale", noiseScale);
        temperatureScale = PlayerPrefs.GetFloat("TemperatureScale", temperatureScale);
        moistureScale = PlayerPrefs.GetFloat("MoistureScale", moistureScale);

        noiseOffsetX = Random.Range(0f, 10000f);
        noiseOffsetZ = Random.Range(0f, 10000f);
        tempOffsetX = Random.Range(0f, 10000f);
        tempOffsetZ = Random.Range(0f, 10000f);
        moistOffsetX = Random.Range(0f, 10000f);
        moistOffsetZ = Random.Range(0f, 10000f);

        StartCoroutine(GenerateChunksGradually());
        StartCoroutine(UpdateChunkColliders());
    }

    public void ClearChunks()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    public void RegenerateMap()
    {
        chunksX = PlayerPrefs.GetInt("ChunksX", chunksX);
        chunksZ = PlayerPrefs.GetInt("ChunksZ", chunksZ);
        generateTrees = PlayerPrefs.GetInt("GenerateTrees", 1) == 1;
        generateRocks = PlayerPrefs.GetInt("GenerateRocks", 1) == 1;
        heightMultiplier = PlayerPrefs.GetFloat("HeightMultiplier", heightMultiplier);
        noiseScale = PlayerPrefs.GetFloat("NoiseScale", noiseScale);
        temperatureScale = PlayerPrefs.GetFloat("TemperatureScale", temperatureScale);
        moistureScale = PlayerPrefs.GetFloat("MoistureScale", moistureScale);

        noiseOffsetX = Random.Range(0f, 10000f);
        noiseOffsetZ = Random.Range(0f, 10000f);
        tempOffsetX = Random.Range(0f, 10000f);
        tempOffsetZ = Random.Range(0f, 10000f);
        moistOffsetX = Random.Range(0f, 10000f);
        moistOffsetZ = Random.Range(0f, 10000f);

        ClearChunks();
        StopAllCoroutines();
        StartCoroutine(GenerateChunksGradually());
    }

    public IEnumerator GenerateChunksGradually()
    {
        Vector3 centerPosition = centerObject != null ? centerObject.position : transform.position;
        int halfChunksX = chunksX / 2;
        int halfChunksZ = chunksZ / 2;
        int centerChunkX = Mathf.FloorToInt(centerPosition.x / chunkSize);
        int centerChunkZ = Mathf.FloorToInt(centerPosition.z / chunkSize);

        List<Vector2Int> chunkCoords = new List<Vector2Int>();

        for (int z = -halfChunksZ; z <= halfChunksZ; z++)
        {
            for (int x = -halfChunksX; x <= halfChunksX; x++)
            {
                chunkCoords.Add(new Vector2Int(x, z));
            }
        }

        int index = 0;
        while (index < chunkCoords.Count)
        {
            for (int i = 0; i < chunksPerFrame && index < chunkCoords.Count; i++, index++)
            {
                int x = chunkCoords[index].x;
                int z = chunkCoords[index].y;
                int chunkX = centerChunkX + x;
                int chunkZ = centerChunkZ + z;
                Vector3 chunkPosition = new Vector3(chunkX * chunkSize, 0, chunkZ * chunkSize);

                GenerateChunk(chunkPosition, x + halfChunksX, z + halfChunksZ);
            }

            yield return null;
        }
    }

    private IEnumerator UpdateChunkColliders()
    {
        WaitForSeconds wait = new WaitForSeconds(colliderCheckInterval);

        while (true)
        {
            List<GameObject> toRemove = new();
            foreach (var pair in chunkColliders)
            {
                GameObject chunk = pair.Key;
                Mesh mesh = pair.Value;

                if (chunk == null) continue;

                float distSqr = (chunk.transform.position - player.position).sqrMagnitude;

                if (distSqr > colliderDistance * colliderDistance)
                {
                    var col = chunk.GetComponent<MeshCollider>();
                    if (col != null) Destroy(col);

                    toRemove.Add(chunk);
                }
            }

            foreach (var chunk in toRemove)
            {
                chunkColliders.Remove(chunk);
            }

            foreach (Transform child in transform)
            {
                float distSqr = (child.position - player.position).sqrMagnitude;

                if (distSqr <= colliderDistance * colliderDistance &&
                    !chunkColliders.ContainsKey(child.gameObject) &&
                    child.TryGetComponent(out MeshFilter mf))
                {
                    Mesh mesh = mf.sharedMesh;

                    MeshCollider newCol = child.gameObject.AddComponent<MeshCollider>();
                    newCol.sharedMesh = mesh;

                    chunkColliders[child.gameObject] = mesh;
                }
            }

            yield return wait;
        }
    }

    void GenerateChunk(Vector3 position, int chunkX, int chunkZ)
    {
        GameObject chunk = new GameObject($"Chunk_{chunkX}_{chunkZ}");
        chunk.transform.parent = transform;
        chunk.transform.position = position;

        MeshFilter mf = chunk.AddComponent<MeshFilter>();
        MeshRenderer mr = chunk.AddComponent<MeshRenderer>();

        Color[] biomeColors;
        Mesh mesh = GenerateMesh(position.x, position.z,
            out List<Vector3> normalTreeSpots,
            out List<Vector3> steppeTreeSpots,
            out Vector3[] rockPositions,
            out Vector3[] ridgePositions,
            out biomeColors,
            out float avgHeight);

        mf.mesh = mesh;
        // mc.sharedMesh = mesh;

        float distSqr = (position - player.position).sqrMagnitude;

        if (distSqr <= colliderDistance * colliderDistance)
        {
            MeshCollider mc = chunk.AddComponent<MeshCollider>();
            mc.sharedMesh = mesh;
            chunkColliders[chunk] = mesh;
        }

        mr.material = terrainMaterial != null ? terrainMaterial : new Material(Shader.Find("Custom/VertexColorLit"));

        if (generateTrees)
        {
            GenerateTrees(normalTreeSpots, steppeTreeSpots, chunk.transform);
            // treePoolManager.GenerateTrees(normalTreeSpots, steppeTreeSpots, chunk.transform);
        }
        if (generateRocks)
        {
            GenerateRocks(rockPositions, chunk.transform);
        }
        GenerateRidges(ridgePositions, chunk.transform);
        GenerateSnowIfNeeded(biomeColors, position, chunk.transform, avgHeight);
    }

    Mesh GenerateMesh(float offsetX, float offsetZ,
        out List<Vector3> normalTreeSpots,
        out List<Vector3> steppeTreeSpots,
        out Vector3[] rockSpots,
        out Vector3[] ridgeSpots,
        out Color[] biomeColors,
        out float averageHeight)
    {
        List<Vector3> collectedRockSpots = new List<Vector3>();
        List<Vector3> collectedRidgeSpots = new List<Vector3>();
        List<Vector3> normalTrees = new List<Vector3>();
        List<Vector3> steppeTrees = new List<Vector3>();

        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        int size = chunkSize;
        Vector3[] vertices = new Vector3[(size + 1) * (size + 1)];
        int[] triangles = new int[size * size * 6];
        Vector2[] uvs = new Vector2[vertices.Length];
        Color[] colors = new Color[vertices.Length];

        float minHeight = float.MaxValue;
        float maxHeight = float.MinValue;

        for (int z = 0, i = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++, i++)
            {
                float sampleX = (x + offsetX + noiseOffsetX) / noiseScale;
                float sampleZ = (z + offsetZ + noiseOffsetZ) / noiseScale;
                float y = Mathf.PerlinNoise(sampleX, sampleZ) * heightMultiplier;

                vertices[i] = new Vector3(x, y, z);
                uvs[i] = new Vector2((float)x / size, (float)z / size);

                minHeight = Mathf.Min(minHeight, y);
                maxHeight = Mathf.Max(maxHeight, y);
            }
        }

        for (int z = 0, ti = 0, vi = 0; z < size; z++, vi++)
        {
            for (int x = 0; x < size; x++, ti += 6, vi++)
            {
                triangles[ti] = vi;
                triangles[ti + 1] = vi + size + 1;
                triangles[ti + 2] = vi + 1;
                triangles[ti + 3] = vi + 1;
                triangles[ti + 4] = vi + size + 1;
                triangles[ti + 5] = vi + size + 2;
            }
        }

        // Grań – tylko jedno wystąpienie na chunk
        List<Vector3> candidateRidgeSpots = new List<Vector3>();

        for (int i = 0, z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++, i++)
            {
                float worldX = x + offsetX;
                float worldZ = z + offsetZ;

                float tempSampleX = (worldX + tempOffsetX) / temperatureScale;
                float tempSampleZ = (worldZ + tempOffsetZ) / temperatureScale;
                float temperature = Mathf.PerlinNoise(tempSampleX, tempSampleZ);

                float moistSampleX = (worldX + moistOffsetX) / moistureScale;
                float moistSampleZ = (worldZ + moistOffsetZ) / moistureScale;
                float moisture = Mathf.PerlinNoise(moistSampleX, moistSampleZ);

                BiomeType currentBiome = GetBiome(temperature, moisture);
                colors[i] = GetBiomeColorFromEnum(currentBiome);

                bool isSnowBiome = (currentBiome == BiomeType.Tundra || currentBiome == BiomeType.ArcticDesert);
                float normalizedHeight = Mathf.InverseLerp(0f, heightMultiplier, vertices[i].y);

                if (isSnowBiome && normalizedHeight > ridgeMinHeight && Random.value < ridgeSpawnChance)
                {
                    candidateRidgeSpots.Add(new Vector3(x, vertices[i].y, z));
                }

                // Drzewa
                float treeChance = treeSpawnChance;

                bool isSteppe = currentBiome == BiomeType.Grassland;

                bool isTreeBiome =
                    currentBiome == BiomeType.TemperateForest ||
                    currentBiome == BiomeType.TropicalForest ||
                    isSteppe;

                if (isTreeBiome)
                {
                    if (isSteppe)
                        treeChance *= 0.3f;

                    if (Random.value < treeChance)
                    {
                        Vector3 treePosition = new Vector3(x, vertices[i].y, z);
                        if (isSteppe)
                            steppeTrees.Add(treePosition);
                        else
                            normalTrees.Add(treePosition);
                    }
                }
            }
        }

        // Dodawanie Grani
        if (candidateRidgeSpots.Count > 0 && Random.value < ridgeSpawnChance)
        {
            Vector3 chosen = candidateRidgeSpots[Random.Range(0, candidateRidgeSpots.Count)];
            collectedRidgeSpots.Add(chosen);
        }

        // Generowanie grup kamieni
        int rockClusters = Random.Range(1, 4); // liczba klastrów na chunk

        for (int c = 0; c < rockClusters; c++)
        {
            int centerX = Random.Range(0, size);
            int centerZ = Random.Range(0, size);
            int centerIndex = centerZ * (size + 1) + centerX;

            float worldX = centerX + offsetX;
            float worldZ = centerZ + offsetZ;

            float tempSampleX = (worldX + tempOffsetX) / temperatureScale;
            float tempSampleZ = (worldZ + tempOffsetZ) / temperatureScale;
            float temperature = Mathf.PerlinNoise(tempSampleX, tempSampleZ);

            float moistSampleX = (worldX + moistOffsetX) / moistureScale;
            float moistSampleZ = (worldZ + moistOffsetZ) / moistureScale;
            float moisture = Mathf.PerlinNoise(moistSampleX, moistSampleZ);

            bool isSnowBiome = temperature <= 0.4f && moisture <= 0.5f;
            if (!isSnowBiome) continue;

            int rocksInCluster = Random.Range(3, 7);

            for (int r = 0; r < rocksInCluster; r++)
            {
                float offsetLocalX = Random.Range(-5f, 5f);
                float offsetLocalZ = Random.Range(-5f, 5f);

                int rx = Mathf.Clamp(centerX + Mathf.RoundToInt(offsetLocalX), 0, size);
                int rz = Mathf.Clamp(centerZ + Mathf.RoundToInt(offsetLocalZ), 0, size);
                int index = rz * (size + 1) + rx;

                Vector3 rockPos = new Vector3(rx, vertices[index].y, rz);
                collectedRockSpots.Add(rockPos);
            }
        }

        int ridgeCount = Mathf.Min(3, candidateRidgeSpots.Count);
        for (int r = 0; r < ridgeCount; r++)
        {
            int index = Random.Range(0, candidateRidgeSpots.Count);
            collectedRidgeSpots.Add(candidateRidgeSpots[index]);
            candidateRidgeSpots.RemoveAt(index);
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.colors = colors;
        mesh.RecalculateNormals();

        float totalHeight = 0f;
        for (int i = 0; i < vertices.Length; i++)
        {
            totalHeight += vertices[i].y;
        }
        averageHeight = totalHeight / vertices.Length;

        normalTreeSpots = normalTrees;
        steppeTreeSpots = steppeTrees;
        rockSpots = collectedRockSpots.ToArray();
        ridgeSpots = collectedRidgeSpots.ToArray();
        biomeColors = colors;
        return mesh;
    }

    BiomeType GetBiome(float temperature, float moisture)
    {
        if (temperature > 0.7f)
        {
            if (moisture > 0.6f) return BiomeType.TropicalForest;
            else if (moisture > 0.3f) return BiomeType.Savanna;
            else return BiomeType.Desert;
        }
        else if (temperature > 0.4f)
        {
            if (moisture > 0.6f) return BiomeType.TemperateForest;
            else if (moisture > 0.3f) return BiomeType.Grassland;
            else return BiomeType.SemiDesert;
        }
        else
        {
            if (moisture > 0.5f) return BiomeType.Tundra;
            else return BiomeType.ArcticDesert;
        }
    }

    Color GetBiomeColor(BiomeType biome)
    {
        switch (biome)
        {
            case BiomeType.TropicalForest: return new Color(0.1f, 0.5f, 0f);
            case BiomeType.Savanna: return new Color(0.9f, 0.8f, 0.3f);
            case BiomeType.Desert: return new Color(0.95f, 0.85f, 0.4f);
            case BiomeType.TemperateForest: return new Color(0.2f, 0.7f, 0.3f);
            case BiomeType.Grassland: return new Color(0.6f, 0.8f, 0.4f);
            case BiomeType.SemiDesert: return new Color(0.8f, 0.8f, 0.5f);
            case BiomeType.Tundra: return new Color(0.8f, 0.9f, 1f);
            case BiomeType.ArcticDesert: return new Color(1f, 1f, 1f);
            default: return Color.magenta; // error
        }
    }

    Color GetBiomeColorFromEnum(BiomeType biome)
    {
        switch (biome)
        {
            case BiomeType.TropicalForest: return new Color(0.1f, 0.5f, 0f);
            case BiomeType.Savanna: return new Color(0.9f, 0.8f, 0.3f);
            case BiomeType.Desert: return new Color(0.95f, 0.85f, 0.4f);
            case BiomeType.TemperateForest: return new Color(0.2f, 0.7f, 0.3f);
            case BiomeType.Grassland: return new Color(0.6f, 0.8f, 0.4f);
            case BiomeType.SemiDesert: return new Color(0.8f, 0.8f, 0.5f);
            case BiomeType.Tundra: return new Color(0.8f, 0.9f, 1f);
            case BiomeType.ArcticDesert: return new Color(1f, 1f, 1f);
            default: return Color.magenta; // error
        }
    }

    void GenerateTrees(List<Vector3> normalPositions, List<Vector3> steppePositions, Transform parent)
    {
        if (treePrefab != null)
        {
            foreach (Vector3 pos in normalPositions)
            {
                Vector3 worldPos = parent.position + pos;
                GameObject tree = Instantiate(treePrefab, worldPos, Quaternion.identity, parent);
                tree.transform.localPosition = pos;
            }
        }

        if (steppeTreePrefab != null)
        {
            foreach (Vector3 pos in steppePositions)
            {
                Vector3 worldPos = parent.position + pos;
                GameObject tree = Instantiate(steppeTreePrefab, worldPos, Quaternion.identity, parent);
                tree.transform.localPosition = pos;
            }
        }
    }

    void GenerateRocks(Vector3[] positions, Transform parent)
    {
        if (rockPrefab == null) return;

        foreach (Vector3 pos in positions)
        {
            Vector3 worldPos = parent.position + pos;

            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            float normalizedHeight = Mathf.InverseLerp(0f, heightMultiplier, pos.y);
            float scaledSize = Mathf.Lerp(rockMinScale, rockMaxScale, normalizedHeight);

            GameObject rock = Instantiate(rockPrefab, worldPos, randomRotation, parent);
            rock.transform.localPosition = new Vector3(pos.x, pos.y, pos.z);
            rock.transform.localScale = Vector3.one * scaledSize;
        }
    }

    void GenerateRidges(Vector3[] positions, Transform parent)
    {
        if (ridgePrefab == null || positions.Length == 0) return;

        foreach (Vector3 startLocal in positions)
        {
            Vector3 basePos = parent.position + startLocal;

            int ridgeLength = Random.Range(5, 10);
            Vector3 direction = new Vector3(1f, 0f, 1f).normalized;
            float spacing = 2f;

            for (int i = 0; i < ridgeLength; i++)
            {
                Vector3 offset = direction * i * spacing;
                Vector3 checkPos = basePos + offset;

                if (Physics.Raycast(new Vector3(checkPos.x, checkPos.y + 50f, checkPos.z), Vector3.down, out RaycastHit hit, 100f))
                {
                    Vector3 spawnPos = hit.point;

                    GameObject ridge = Instantiate(ridgePrefab, spawnPos, Quaternion.Euler(0f, 45f, 0f), parent);
                    ridge.transform.localScale = new Vector3(10.5f, 10.5f, 10.5f);
                }
            }
        }
    }

    void GenerateSnowIfNeeded(Color[] biomeColors, Vector3 chunkPosition, Transform parent, float terrainHeight)
    {
        int snowPixelCount = 0;
        foreach (Color c in biomeColors)
        {
            if (c == new Color(1f, 1f, 1f))
            {
                snowPixelCount++;
            }
        }

        float snowCoverage = (float)snowPixelCount / biomeColors.Length;

        if (snowCoverage > 0.2f && snowPrefab != null)
        {
            GameObject snow = Instantiate(snowPrefab, chunkPosition + new Vector3(chunkSize / 2f, terrainHeight + 10f, chunkSize / 2f), Quaternion.identity, parent);

            ParticleSystem ps = snow.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(chunkSize, 1f, chunkSize);
            }

            snow.transform.localScale = Vector3.one;
        }
    }

    public int GetGeneratedObjectsCount()
    {
        int count = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            count += transform.GetChild(i).childCount; // obiekty w chunkach
            count += 1; // chunk
        }
        return count;
    }
}
