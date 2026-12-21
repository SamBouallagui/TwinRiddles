using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string firstLevel = "Level1_VeiledHall";

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play() { SceneManager.LoadScene(firstLevel); }

    public void Quit()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}