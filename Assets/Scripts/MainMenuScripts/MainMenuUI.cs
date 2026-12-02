using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private string levelSelectionSceneName = "LevelSelection";

    public void GoToLevelSelection()
    {
        SceneManager.LoadScene(levelSelectionSceneName);
    }
}
