using System;
using UnityEngine;

public class InsightVision : MonoBehaviour
{
    public KeyCode key = KeyCode.Q;
    public string hiddenLayerName = "Hidden";
    public float aimRange = 30f;

    ThirdPersonController controller;
    Camera cam;
    int hiddenMask;
    public static bool Active;

    void Awake()
    {
        controller = GetComponent<ThirdPersonController>();
        hiddenMask = 1 << LayerMask.NameToLayer(hiddenLayerName);
    }

    void Start()
    {
        cam = Camera.main;
        cam.cullingMask &= ~hiddenMask;
    }

    void Update()
    {
        bool isActiveHero = controller == null || controller.inputEnabled;
        bool holding = isActiveHero && Input.GetKey(key);
        Active = holding;

        if (holding) cam.cullingMask |= hiddenMask;
        else cam.cullingMask &= ~hiddenMask;

        if (holding) AimAtSigil();
    }

    void AimAtSigil()
    {
        RaycastHit[] hits = Physics.RaycastAll(cam.transform.position, cam.transform.forward, aimRange, ~0, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponent<CharacterController>() != null) continue;
            Switch sw = hit.collider.GetComponentInParent<Switch>();
            if (sw != null) sw.Aim(Time.deltaTime);
            break;
        }
    }
}