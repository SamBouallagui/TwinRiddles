using UnityEngine;

/// <summary>
/// Orbit camera behind the target. The mouse rotates it, and it moves closer
/// when a wall is between the camera and the hero.
/// Mouse sensitivity is read from PlayerPrefs ("mouseSensitivity") so the settings menu can change it later.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f);
    public float distance = 4.5f;
    public float minPitch = -20f;
    public float maxPitch = 60f;
    public float collisionRadius = 0.25f;

    float yaw;
    float pitch = 15f;

    void Start()
    {
        yaw = transform.eulerAngles.y;
        LockCursor(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) LockCursor(false);
        if (Time.timeScale > 0f && Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            float sens = PlayerPrefs.GetFloat("mouseSensitivity", 3f);
            yaw += Input.GetAxis("Mouse X") * sens;
            pitch -= Input.GetAxis("Mouse Y") * sens;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Vector3 pivot = target.position + pivotOffset;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 backDir = rotation * Vector3.back;

        // pull the camera in if something (other than the hero) is in the way
        float dist = distance;
        RaycastHit[] hits = Physics.SphereCastAll(pivot, collisionRadius, backDir, distance, ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(target)) continue;
            if (hit.collider.GetComponentInParent<CharacterController>() != null) continue; // ignore every hero
            if (hit.distance > 0f && hit.distance < dist) dist = hit.distance;
        }
        dist = Mathf.Max(0.6f, dist);

        transform.position = pivot + backDir * dist;
        transform.rotation = rotation;
    }

    static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
