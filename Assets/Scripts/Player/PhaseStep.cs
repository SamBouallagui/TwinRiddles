using UnityEngine;

public class PhaseStep : MonoBehaviour
{
    public KeyCode key = KeyCode.F;
    public string veilLayerName = "Veil";
    public float dashDistance = 5f;
    public float dashDuration = 0.35f;
    public float cooldown = 1.5f;

    ThirdPersonController controller;
    CharacterController cc;
    int veilLayer;
    float dashTimer;
    float cooldownTimer;

    void Awake()
    {
        controller = GetComponent<ThirdPersonController>();
        cc = GetComponent<CharacterController>();
        veilLayer = LayerMask.NameToLayer(veilLayerName);
    }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        bool active = controller == null || controller.inputEnabled;
        if (active && dashTimer <= 0f && cooldownTimer <= 0f && Input.GetKeyDown(key))
        {
            dashTimer = dashDuration;
            cooldownTimer = cooldown;
            Physics.IgnoreLayerCollision(gameObject.layer, veilLayer, true);
        }

        if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            Vector3 flat = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
            cc.Move(flat * (dashDistance / dashDuration) * Time.deltaTime);

            if (dashTimer <= 0f)
                Physics.IgnoreLayerCollision(gameObject.layer, veilLayer, false);
        }
    }

    void OnDisable()
    {
        Physics.IgnoreLayerCollision(gameObject.layer, veilLayer, false);
    }
}