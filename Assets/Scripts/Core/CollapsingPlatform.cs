using UnityEngine;

public class CollapsingPlatform : MonoBehaviour
{
    public float collapseDelay = 1f;
    public float respawnDelay = 3f;

    Collider col;
    Renderer rend;
    ThirdPersonController[] heroes;
    float collapseAt = -1f;
    float respawnAt = -1f;

    void Start()
    {
        col = GetComponent<Collider>();
        rend = GetComponent<Renderer>();
        heroes = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);
    }

    void Update()
    {
        if (!col.enabled)
        {
            if (Time.time >= respawnAt) { col.enabled = true; rend.enabled = true; }
            return;
        }

        if (collapseAt < 0f)
        {
            Bounds b = col.bounds;
            foreach (var h in heroes)
            {
                Vector3 p = h.transform.position;
                if (p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z &&
                    p.y >= b.max.y - 0.3f && p.y <= b.max.y + 0.6f)
                { collapseAt = Time.time + collapseDelay; break; }
            }
        }
        else if (Time.time >= collapseAt)
        {
            collapseAt = -1f;
            col.enabled = false;
            rend.enabled = false;
            respawnAt = Time.time + respawnDelay;
        }
    }
}