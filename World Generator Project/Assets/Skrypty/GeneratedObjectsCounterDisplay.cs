using UnityEngine;

public class GeneratedObjectsCounterDisplay : MonoBehaviour
{
    public ProceduralTerrain proceduralTerrain;
    private GUIStyle guiStyle;

    private int totalObjects = 0;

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
        if (proceduralTerrain == null) return;

        totalObjects = proceduralTerrain.GetGeneratedObjectsCount();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(Screen.width - 200, 40, 190, 40), $"Objects: {totalObjects}", guiStyle);
    }
}
