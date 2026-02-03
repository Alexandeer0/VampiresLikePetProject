using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject menuWindow, levelWindow;

    public void StartPressed()
    {
        menuWindow.SetActive(false);
        levelWindow.SetActive(true);
    }

    public void LevelPressed(int id)
    {
        StaticLevelInfo.id = id;
        StaticLevelInfo.name = SetLevelById(id);
        SceneManager.LoadScene("Game");
    }

    public void ReturnPressed()
    {
        levelWindow.SetActive(false);
        menuWindow.SetActive(true);
    }

    public void ExitPressed()
    {
        Application.Quit();
    }

    public string SetLevelById(int id)
    {
        switch (id)
        {
            case 0: return "Desert";
            case 1: return "Forest";
        }
        return null;
    }

    void Start()
    {
        PlayerStatsController.PlayerStatsCheck();
    }
}
