using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public string nextSceneName = "";

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        winPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void ShowWin() { Show(winPanel); }
    public void ShowGameOver() { Show(gameOverPanel); }

    void Show(GameObject panel)
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void NextLevel() { Load(nextSceneName); }
    public void Retry() { Load(SceneManager.GetActiveScene().name); }
    public void ToMenu() { Load("MainMenu"); }

    void Load(string scene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}