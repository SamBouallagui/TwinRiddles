using UnityEngine;
using UnityEngine.AI;

public class Guardian : MonoBehaviour
{
    public Transform[] waypoints;
    public float patrolSpeed = 1.8f;
    public float chaseSpeed = 3f;
    public float sightRange = 5.5f;
    public float hitRange = 1.2f;

    NavMeshAgent agent;
    ThirdPersonController[] heroes;
    int wp;
    float stunUntil;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        heroes = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);
        GoNext();
    }

    public void Stun(float seconds) { stunUntil = Time.time + seconds; }

    void Update()
    {
        if (Time.time < stunUntil) { agent.isStopped = true; return; }
        agent.isStopped = false;

        ThirdPersonController target = null;
        float best = sightRange;
        foreach (var h in heroes)
        {
            Vector3 flat = transform.position - h.transform.position;
            flat.y = 0f;
            float d = flat.magnitude;
            if (d < best) { best = d; target = h; }
        }

        if (target != null)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(target.transform.position);
            if (best <= hitRange && Hearts.Instance != null) Hearts.Instance.Hurt(target);
        }
        else
        {
            agent.speed = patrolSpeed;
            if (waypoints.Length > 0 && !agent.pathPending && agent.remainingDistance < 0.5f) GoNext();
        }
    }

    void GoNext()
    {
        if (waypoints.Length == 0) return;
        agent.SetDestination(waypoints[wp].position);
        wp = (wp + 1) % waypoints.Length;
    }
}