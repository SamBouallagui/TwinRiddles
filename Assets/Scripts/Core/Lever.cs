using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    public Switch target;
    public string prompt = "Pull lever";
    public float maxUseDistance = 2.5f;

    public string Prompt => prompt;

    public void Interact()
    {
        if (target == null) return;
        foreach (var h in FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None))
        {
            if (h.inputEnabled && Vector3.Distance(h.transform.position, transform.position) <= maxUseDistance)
            {
                target.Toggle();
                return;
            }
        }
    }
}