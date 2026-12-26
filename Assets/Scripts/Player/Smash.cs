using UnityEngine;

public class Smash : MonoBehaviour
{
    public KeyCode key = KeyCode.F;
    public float reach = 1.5f;
    public float radius = 1.3f;
    public float cooldown = 0.8f;

    ThirdPersonController controller;
    float nextTime;

    void Awake() { controller = GetComponent<ThirdPersonController>(); }

    void Update()
    {
        bool active = controller == null || controller.inputEnabled;
        if (!active || Time.time < nextTime || !Input.GetKeyDown(key)) return;
        nextTime = Time.time + cooldown;

        Vector3 center = transform.position + Vector3.up + transform.forward * reach;
        foreach (Collider c in Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Ignore))
        {
            CrackedWall wall = c.GetComponentInParent<CrackedWall>();
            if (wall != null) wall.Smash();
            Guardian g = c.GetComponentInParent<Guardian>();
            if (g != null) g.Stun(5f);  
        }
    }
}