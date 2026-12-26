using UnityEngine;

// Shared look for on-screen messages: dark indigo box with a gold border, and heart icons.
public static class HudStyle
{
    static Texture2D box, heart;
    static GUIStyle style;
    static readonly Color Gold = new Color(0.84f, 0.69f, 0.36f);

    static float Scale { get { return Mathf.Max(0.6f, Screen.height / 1080f); } }

    public static void Message(float centerY, string text)
    {
        if (box == null) box = MakeBox();
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            style.normal.background = box;
            style.normal.textColor = new Color(0.96f, 0.91f, 0.78f);
            style.border = new RectOffset(6, 6, 6, 6);
        }
        style.fontSize = Mathf.RoundToInt(28 * Scale);
        Vector2 size = style.CalcSize(new GUIContent(text));
        float w = size.x + 50 * Scale, h = size.y + 20 * Scale;
        GUI.Label(new Rect((Screen.width - w) / 2f, centerY - h / 2f, w, h), text, style);
    }

    public static void Heart(int index, bool full)
    {
        if (heart == null) heart = MakeHeart();
        float s = 52 * Scale;
        Rect r = new Rect(20 + index * (s + 8), 20, s, s);
        GUI.color = Gold;
        GUI.DrawTexture(r, heart);
        GUI.color = full ? new Color(0.88f, 0.16f, 0.25f) : new Color(0.14f, 0.11f, 0.22f);
        GUI.DrawTexture(new Rect(r.x + s * 0.09f, r.y + s * 0.09f, s * 0.82f, s * 0.82f), heart);
        GUI.color = Color.white;
    }

    static Texture2D MakeBox()
    {
        const int N = 32;
        var t = new Texture2D(N, N);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                bool edge = x < 3 || y < 3 || x > N - 4 || y > N - 4;
                t.SetPixel(x, y, edge ? Gold : new Color(0.09f, 0.07f, 0.17f, 0.9f));
            }
        t.Apply();
        return t;
    }

    static Texture2D MakeHeart()
    {
        const int N = 64;
        var t = new Texture2D(N, N);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float u = (x - 31.5f) / 26f, v = (y - 35f) / 26f;
                float a = u * u + v * v - 1f;
                t.SetPixel(x, y, a * a * a - u * u * v * v * v <= 0f ? Color.white : Color.clear);
            }
        t.Apply();
        return t;
    }
}
