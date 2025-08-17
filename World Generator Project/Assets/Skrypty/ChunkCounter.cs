using UnityEngine;

public class ChunkCounter : MonoBehaviour
{
    public ProceduralTerrain terrain;
    private GUIStyle guiStyle;

    void Start()
    {
        guiStyle = new GUIStyle();
        guiStyle.fontSize = 20;
        guiStyle.normal.textColor = Color.white;
        guiStyle.alignment = TextAnchor.UpperRight;
        guiStyle.padding = new RectOffset(10, 10, 10, 10);
    }

    void OnGUI()
    {
        if (terrain != null)
        {
            int count = terrain.transform.childCount;
            GUI.Label(new Rect(Screen.width - 200, 10, 190, 40), $"Chunks: {count}", guiStyle);
        }
        else
        {
            GUI.Label(new Rect(Screen.width - 200, 10, 190, 40), "No Chunk Data", guiStyle);
        }
    }
}
