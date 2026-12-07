using UnityEngine;

public class ToggleObject : MonoBehaviour, IInteractable
{
    public string prompt = "Use";
    public GameObject target;

    public string Prompt => prompt;
    public void Interact() { target.SetActive(!target.activeSelf); }
}