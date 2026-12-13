using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // one manager for the whole game

    [SerializeField] InGameUIManager _inGameUIManager;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        Time.timeScale = 0f; // pause while the main menu is open
    }

    public void StartGame()
    {
        Time.timeScale = 1f; // unpause
        _inGameUIManager.ShowInGameUI();
    }

    public void GameOver()
    {
        Time.timeScale = 0f; // freeze the game
        _inGameUIManager.ShowGameOverPanel();
    }

    public void ResetGame()
    {
        SceneManager.LoadScene(0); // reload the scene = fresh start
    }
}