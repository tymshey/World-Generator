using UnityEngine;

public class RidgeRootSetup : MonoBehaviour
{
    public GameObject ridgePrefab;

    public void CreateRidgeRoot(Vector3 spawnPosition, Transform parent)
    {
        if (ridgePrefab == null)
        {
            Debug.LogWarning("ridgePrefab nie jest przypisany!");
            return;
        }

        GameObject ridgeRoot = new GameObject("RidgeRoot");
        ridgeRoot.transform.position = spawnPosition;
        ridgeRoot.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
        ridgeRoot.transform.localScale = Vector3.one;
        ridgeRoot.transform.parent = parent;

        GameObject ridgeInstance = Instantiate(ridgePrefab, ridgeRoot.transform);
        ridgeInstance.transform.localRotation = Quaternion.identity;
        ridgeInstance.transform.localScale = Vector3.one * 10.5f;

        Bounds bounds = GetBounds(ridgeInstance);

        float offsetY = bounds.min.y;

        ridgeInstance.transform.localPosition = new Vector3(0f, -offsetY, 0f);
    }

    private Bounds GetBounds(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return new Bounds(Vector3.zero, Vector3.zero);

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        Vector3 localCenter = obj.transform.InverseTransformPoint(bounds.center);
        Vector3 localSize = bounds.size;

        return new Bounds(localCenter, localSize);
    }
}