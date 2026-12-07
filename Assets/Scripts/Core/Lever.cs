using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    public Switch target;
    public string prompt = "Pull lever";

    public string Prompt => prompt;
    public void Interact() { if (target != null) target.Toggle(); }
}