using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ExitZone : MonoBehaviour
{
    public UnityEvent onComplete;

    readonly HashSet<ThirdPersonController> inside = new HashSet<ThirdPersonController>();
    bool done;
    int total;

    void Start()
    {
        total = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None).Length;
    }

    void OnTriggerEnter(Collider other)
    {
        ThirdPersonController hero = other.GetComponent<ThirdPersonController>();
        if (hero == null) return;
        inside.Add(hero);
        if (!done && inside.Count >= total)
        {
            done = true;
            onComplete.Invoke();
        }
    }

    void OnTriggerExit(Collider other)
    {
        ThirdPersonController hero = other.GetComponent<ThirdPersonController>();
        if (hero != null && !done) inside.Remove(hero);
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 28, alignment = TextAnchor.MiddleCenter };
        style.normal.textColor = Color.white;

        if (done)
            GUI.Label(new Rect(0, 60, Screen.width, 50), "LEVEL COMPLETE", style);
        else if (inside.Count > 0)
            GUI.Label(new Rect(0, 60, Screen.width, 50), "Heroes at the exit: " + inside.Count + "/" + total, style);
    }
}