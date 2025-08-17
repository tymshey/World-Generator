using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GoToOpenMap : MonoBehaviour
{
    [SerializeField] private string loadedSceneName = "openworld"; // Nazwa ładowanej sceny
    [SerializeField] private Button button; // Przycisk, który uruchamia przejście

    private void Start()
    {
        if (button != null)
        {
            button.onClick.AddListener(LoadSceneWithName);
        }
        else
        {
            Debug.LogWarning("Nie przypisano przycisku w Inspectorze!");
        }
    }

    private void LoadSceneWithName()
    {
        SceneManager.LoadScene(loadedSceneName);
    }
}
