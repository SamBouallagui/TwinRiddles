using UnityEngine;

/// <summary>
/// Moves a hero with a CharacterController.
/// Movement is relative to the camera: W always goes "away from the camera".
/// Only the hero with inputEnabled = true reads the keyboard (used by HeroSwitcher).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    public HeroData data;
    public bool inputEnabled = true;
    public float gravity = -25f;

    CharacterController controller;
    Transform cam;
    float verticalVelocity;

    public bool IsGrounded { get { return controller.isGrounded; } }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (data == null)
        {
            Debug.LogError("ThirdPersonController on " + name + " has no HeroData assigned.");
            return;
        }
        if (cam == null && Camera.main != null) cam = Camera.main.transform;

        // 1) read input (zero if this hero is not the active one)
        Vector2 input = Vector2.zero;
        bool sprint = false;
        bool jumpPressed = false;
        if (inputEnabled)
        {
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);
            sprint = Input.GetKey(KeyCode.LeftShift);
            jumpPressed = Input.GetButtonDown("Jump");
        }

        // 2) turn the input into a world direction using the camera's heading
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        if (cam != null)
        {
            forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        }
        Vector3 moveDir = forward * input.y + right * input.x;

        // 3) face the direction we walk
        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, data.turnSpeed * Time.deltaTime);
        }

        // 4) gravity and jump
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f;   // small push keeps us glued to the floor
            if (jumpPressed) verticalVelocity = Mathf.Sqrt(2f * -gravity * data.jumpHeight);
        }
        verticalVelocity += gravity * Time.deltaTime;

        // 5) move
        float speed = sprint ? data.sprintSpeed : data.walkSpeed;
        Vector3 velocity = moveDir * speed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}
