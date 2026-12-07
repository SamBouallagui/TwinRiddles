using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        ThirdPersonController hero = other.GetComponent<ThirdPersonController>();
        if (hero != null && Hearts.Instance != null)
            Hearts.Instance.SetCheckpoint(hero, transform.position + Vector3.up * 0.1f);
    }
}