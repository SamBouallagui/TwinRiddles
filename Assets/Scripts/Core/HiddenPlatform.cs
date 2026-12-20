using UnityEngine;

public class HiddenPlatform : MonoBehaviour
{
    Collider[] cols;

    void Awake() { cols = GetComponentsInChildren<Collider>(); }

    void Update()
    {
        foreach (Collider c in cols) c.enabled = InsightVision.Active;
    }
}