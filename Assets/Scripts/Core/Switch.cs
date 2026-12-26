using UnityEngine;

public class Switch : MonoBehaviour
{
    public enum Mode { Lever, Plate, Latched, Sigil }
    public Mode mode = Mode.Plate;
    public Renderer indicator;
    public Color offColor = new Color(0.85f, 0.2f, 0.2f);
    public Color onColor = new Color(0.2f, 0.9f, 0.4f);

    [Header("Sigil only")]
    public float chargeNeeded = 1f;
    public float litDuration = 10f;
    [Header("Lever only")]
    public float autoOffSeconds = 0f;

    public bool IsOn { get; private set; }

    int occupants;
    float charge;
    float litTimer;
    float leverTimer;
    bool aimed;

    void Start() { Refresh(); }

    void Update()
    {
        if (mode == Mode.Lever && IsOn && autoOffSeconds > 0f)
        {
            leverTimer -= Time.deltaTime;
            if (leverTimer <= 0f) { IsOn = false; Refresh(); }
        }
        if (mode != Mode.Sigil) return;

        if (IsOn)
        {
            litTimer -= Time.deltaTime;
            if (litTimer <= 0f) { IsOn = false; Refresh(); }
        }
        else
        {
            if (!aimed) charge = 0f;
            if (indicator != null)
                indicator.material.color = Color.Lerp(offColor, Color.yellow, charge / chargeNeeded);
        }
        aimed = false;
    }

    public void Aim(float dt)
    {
        if (mode != Mode.Sigil || IsOn) return;
        aimed = true;
        charge += dt;
        if (charge >= chargeNeeded)
        {
            charge = 0f;
            litTimer = litDuration;
            IsOn = true;
            Refresh();
        }
    }
    public void SetOn(bool value)
    {
        IsOn = value;
        Refresh();
    }
    public void Toggle()
    {
        if (mode != Mode.Lever) return;
        IsOn = !IsOn;
        leverTimer = autoOffSeconds;
        Refresh();
    }

    bool Counts(Collider c)
    {
        return c.attachedRigidbody != null || c.GetComponent<HeavyActor>() != null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (mode != Mode.Plate && mode != Mode.Latched) return;
        if (!Counts(other)) return;
        occupants++;
        IsOn = mode == Mode.Latched ? true : occupants > 0;
        Refresh();
    }

    void OnTriggerExit(Collider other)
    {
        if (mode != Mode.Plate || !Counts(other)) return;
        occupants = Mathf.Max(0, occupants - 1);
        IsOn = occupants > 0;
        Refresh();
    }

    void Refresh()
    {
        if (indicator != null) indicator.material.color = IsOn ? onColor : offColor;
    }
}