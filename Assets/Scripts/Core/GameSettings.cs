using UnityEngine;

public static class GameSettings
{
    public static bool French => PlayerPrefs.GetInt("language", 0) == 1; // 0 = English, 1 = French
}