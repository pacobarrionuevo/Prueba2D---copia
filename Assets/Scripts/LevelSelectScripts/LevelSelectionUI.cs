using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionUI : MonoBehaviour
{
    [SerializeField] private string level1 = "Level1";
    [SerializeField] private string level2 = "Level2";
    [SerializeField] private string level3 = "Level3";
    [SerializeField] private string mainMenu = "MainMenu";

    public void LoadLevel1()
    {
        SceneManager.LoadScene(level1);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenu);
    }
}
