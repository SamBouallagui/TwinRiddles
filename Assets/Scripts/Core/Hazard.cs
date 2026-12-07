using UnityEngine;

public class Hazard : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        ThirdPersonController hero = other.GetComponent<ThirdPersonController>();
        if (hero != null && Hearts.Instance != null) Hearts.Instance.Hurt(hero);
    }
}