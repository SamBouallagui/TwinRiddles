using UnityEngine;

public class MovingHazard : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(0f, 0f, 4f);
    public float speed = 0.5f;
    public float phase = 0f;

    Vector3 start;

    void Start() { start = transform.position; }

    void Update()
    {
        float t = Mathf.PingPong(Time.time * speed + phase, 1f);
        transform.position = start + moveOffset * (t - 0.5f);
    }
}