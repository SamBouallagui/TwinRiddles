using System;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    public float range = 10f;
    public KeyCode key = KeyCode.E;

    IInteractable current;

    void Update()
    {
        current = null;
        RaycastHit[] hits = Physics.RaycastAll(transform.position, transform.forward, range, ~0, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponent<CharacterController>() != null) continue;
            current = hit.collider.GetComponentInParent<IInteractable>();
            break; 
        }

        if (current != null && Input.GetKeyDown(key)) current.Interact();
    }

    void OnGUI()
    {
        if (current != null)
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 + 40, 250, 30), "[E] " + current.Prompt);
    }
}