using UnityEngine;

// Tilts a character model from side to side while its parent is moving.
public class WalkWobble : MonoBehaviour
{
    public float speed = 10f;
    public float angle = 5f;
    Vector3 lastPosition;

    void Update()
    {
        Vector3 position = transform.parent.position;
        bool moving = Vector3.Distance(position, lastPosition) > 0.001f;
        lastPosition = position;

        float tilt = moving ? Mathf.Sin(Time.time * speed) * angle : 0f;
        transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
    }
}
