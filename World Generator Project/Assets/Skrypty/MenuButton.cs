using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour
{
    public string sceneToLoad = "menu"; // scena do załadowania
    public Button menuButton; // przycisk MenuBtn

    void Start()
    {
        if (menuButton != null)
        {
            menuButton.onClick.AddListener(ChangeScene);
        }
        else
        {
            Debug.LogWarning("Nie przypisano przycisku MenuBtn w Inspectorze!");
        }
    }

    void ChangeScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
