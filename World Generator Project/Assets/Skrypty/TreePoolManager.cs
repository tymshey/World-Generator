using UnityEngine;
using System.Collections.Generic;

public class TreePoolManager : MonoBehaviour
{
    public GameObject treePrefab;
    public GameObject steppeTreePrefab;
    public int poolSize = 500;

    private List<GameObject> normalTreePool = new();
    private List<GameObject> steppeTreePool = new();

    private Dictionary<Transform, List<GameObject>> activeTreesByChunk = new();

    void Start()
    {
        InitializePool(treePrefab, poolSize, normalTreePool);
        InitializePool(steppeTreePrefab, poolSize, steppeTreePool);
    }

    private void InitializePool(GameObject prefab, int size, List<GameObject> pool)
    {
        if (prefab == null) return;

        for (int i = 0; i < size; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    public void GenerateTrees(List<Vector3> normalPositions, List<Vector3> steppePositions, Transform chunk)
    {
        ClearTreesForChunk(chunk);

        List<GameObject> usedTrees = new();

        usedTrees.AddRange(ActivateTreesFromPool(normalPositions, normalTreePool, chunk));
        usedTrees.AddRange(ActivateTreesFromPool(steppePositions, steppeTreePool, chunk));

        activeTreesByChunk[chunk] = usedTrees;
    }

    private List<GameObject> ActivateTreesFromPool(List<Vector3> positions, List<GameObject> pool, Transform parent)
    {
        List<GameObject> used = new();
        int count = Mathf.Min(positions.Count, pool.Count);

        for (int i = 0; i < count; i++)
        {
            GameObject tree = pool[i];

            tree.transform.SetParent(parent);
            tree.transform.localPosition = positions[i];
            tree.transform.localRotation = Quaternion.identity;
            tree.SetActive(true);

            used.Add(tree);
        }

        return used;
    }

    public void ClearTreesForChunk(Transform chunk)
    {
        if (activeTreesByChunk.TryGetValue(chunk, out List<GameObject> trees))
        {
            foreach (var tree in trees)
            {
                tree.SetActive(false);
                tree.transform.SetParent(null);
            }
            activeTreesByChunk.Remove(chunk);
        }
    }
}
