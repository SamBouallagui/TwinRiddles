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
        if (Time.timeScale == 0f) return;

        if (done)
            HudStyle.Message(Screen.height * 0.1f, "LEVEL COMPLETE");
        else if (inside.Count > 0)
            HudStyle.Message(Screen.height * 0.1f, "Heroes at the exit: " + inside.Count + "/" + total);
    }
}