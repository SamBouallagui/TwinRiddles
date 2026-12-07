using UnityEngine;

public class SignalDoor : MonoBehaviour
{
    public Switch[] inputs;
    public Vector3 openOffset = new Vector3(0f, 3.2f, 0f);
    public float speed = 3f;

    Vector3 closedPos;

    void Start() { closedPos = transform.position; }

    void Update()
    {
        bool open = inputs.Length > 0;
        foreach (Switch s in inputs)
            if (s == null || !s.IsOn) { open = false; break; }

        Vector3 target = open ? closedPos + openOffset : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
}