using TMPro;
using UnityEngine;

public class Tablet : MonoBehaviour, IInteractable
{
    [TextArea(4, 10)] public string textEN;
    [TextArea(4, 10)] public string textFR;
    public GameObject panel;
    public TMP_Text label;
    public float readRange = 10f;

    ThirdPersonController[] heroes;

    public string Prompt => GameSettings.French ? "Lire la tablette" : "Read the tablet";

    void Start() { heroes = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None); }

    public void Interact()
    {
        bool show = !panel.activeSelf;
        panel.SetActive(show);
        if (show) label.text = GameSettings.French ? textFR : textEN;
    }

    void Update()
    {
        if (!panel.activeSelf) return;
        foreach (var h in heroes)
            if (Vector3.Distance(h.transform.position, transform.position) < readRange) return;
        panel.SetActive(false); 
    }
}