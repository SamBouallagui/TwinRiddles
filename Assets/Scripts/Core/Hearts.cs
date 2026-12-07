using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Hearts : MonoBehaviour
{
    public static Hearts Instance;

    public int maxHearts = 3;
    public float invulnerableTime = 1f;

    public int Current { get; private set; }
    public bool IsGameOver { get; private set; }

    readonly Dictionary<ThirdPersonController, Vector3> checkpoints = new Dictionary<ThirdPersonController, Vector3>();
    float invulnerableUntil;

    void Awake()
    {
        Instance = this;
        Current = maxHearts;
        Time.timeScale = 1f;
    }

    void Start()
    {
        foreach (var h in FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None))
            checkpoints[h] = h.transform.position;
    }

    void Update()
    {
        if (IsGameOver && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void SetCheckpoint(ThirdPersonController hero, Vector3 pos)
    {
        checkpoints[hero] = pos;
    }

    public void Hurt(ThirdPersonController hero)
    {
        if (IsGameOver || Time.time < invulnerableUntil) return;

        Current--;
        invulnerableUntil = Time.time + invulnerableTime;
        Respawn(hero);

        if (Current <= 0)
        {
            IsGameOver = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void Respawn(ThirdPersonController hero)
    {
        CharacterController cc = hero.GetComponent<CharacterController>();
        cc.enabled = false;
        hero.transform.position = checkpoints.ContainsKey(hero) ? checkpoints[hero] : hero.transform.position;
        cc.enabled = true;
    }

    void OnGUI()
    {
        for (int i = 0; i < maxHearts; i++)
        {
            GUI.color = i < Current ? new Color(0.9f, 0.15f, 0.2f) : new Color(0.25f, 0.25f, 0.25f);
            GUI.DrawTexture(new Rect(20 + i * 44, 20, 36, 36), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;

        if (IsGameOver)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 40, alignment = TextAnchor.MiddleCenter };
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(0, Screen.height / 2 - 40, Screen.width, 80), "GAME OVER - press R to retry", style);
        }
    }
}