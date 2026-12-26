using UnityEngine;
using UnityEngine.SceneManagement;

public class GameAudio : MonoBehaviour
{
    AudioSource music, sfx;
    AudioClip switchClip, hurtClip, winClip, loseClip;
    Switch[] switches;
    bool[] wasOn;
    int hearts;
    bool ended;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var go = new GameObject("GameAudio");
        DontDestroyOnLoad(go);
        go.AddComponent<GameAudio>();
    }

    void Awake()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);
        music = gameObject.AddComponent<AudioSource>();
        sfx = gameObject.AddComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>("Audio/music");
        music.loop = true;
        music.volume = 0.35f;
        music.Play();
        switchClip = Resources.Load<AudioClip>("Audio/switch");
        hurtClip = Resources.Load<AudioClip>("Audio/hurt");
        winClip = Resources.Load<AudioClip>("Audio/win");
        loseClip = Resources.Load<AudioClip>("Audio/lose");
        SceneManager.sceneLoaded += OnLoaded;
        Scan();
    }

    void OnLoaded(Scene s, LoadSceneMode m) { Scan(); }

    void Scan()
    {
        switches = FindObjectsByType<Switch>(FindObjectsSortMode.None);
        wasOn = new bool[switches.Length];
        hearts = -1;
        ended = false;
    }

    void Update()
    {
        for (int i = 0; i < switches.Length; i++)
        {
            Switch s = switches[i];
            if (s == null) continue;
            if (s.IsOn && !wasOn[i] && s.indicator != null) sfx.PlayOneShot(switchClip);
            wasOn[i] = s.IsOn;
        }

        if (Hearts.Instance != null)
        {
            if (hearts >= 0 && Hearts.Instance.Current < hearts) sfx.PlayOneShot(hurtClip);
            hearts = Hearts.Instance.Current;
        }

        LevelManager lm = LevelManager.Instance;
        if (!ended && lm != null && lm.winPanel != null && lm.gameOverPanel != null)
        {
            if (lm.winPanel.activeSelf) { ended = true; sfx.PlayOneShot(winClip); }
            else if (lm.gameOverPanel.activeSelf) { ended = true; sfx.PlayOneShot(loseClip); }
        }
    }
}
