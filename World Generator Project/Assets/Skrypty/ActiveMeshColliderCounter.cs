using UnityEngine;

public class ActiveMeshColliderCounter : MonoBehaviour
{
    private GUIStyle guiStyle;
    private int activeMeshColliderCount = 0;

    void Start()
    {
        guiStyle = new GUIStyle();
        guiStyle.fontSize = 20;
        guiStyle.normal.textColor = Color.white;
        guiStyle.alignment = TextAnchor.UpperRight;
        guiStyle.padding = new RectOffset(10, 10, 10, 10);
    }

    void Update()
    {
        MeshCollider[] meshColliders = FindObjectsOfType<MeshCollider>(true);

        activeMeshColliderCount = 0;
        foreach (var mc in meshColliders)
        {
            if (mc.enabled && mc.gameObject.activeInHierarchy)
            {
                activeMeshColliderCount++;
            }
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(Screen.width - 220, 70, 210, 40), 
            $"Active MeshColliders: {activeMeshColliderCount}", guiStyle);
    }
}