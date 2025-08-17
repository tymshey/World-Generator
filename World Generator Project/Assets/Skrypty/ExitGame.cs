using UnityEngine;
using UnityEngine.UI;

public class ExitGame : MonoBehaviour
{
    [SerializeField] private Button exitButton; // Przycisk do zamknięcia gry

    void Start()
    {
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(QuitGame);
        }
        else
        {
            Debug.LogWarning("Nie przypisano przycisku ExitButton w Inspectorze!");
        }
    }

    void QuitGame()
    {
        Debug.Log("Zamykanie");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Tylko do testów w edytorze
#endif
    }
}
