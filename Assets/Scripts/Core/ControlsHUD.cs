using TMPro;
using UnityEngine;

public class ControlsHUD : MonoBehaviour
{
    public TMP_Text label;
    ThirdPersonController[] heroes;

    void Start() { heroes = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None); }

    void Update()
    {
        bool fr = GameSettings.French;
        string who = "", power = "";

        foreach (var h in heroes)
        {
            if (!h.inputEnabled) continue;
            if (h.GetComponent<InsightVision>() != null)
            {
                who = "SEER";
                power = fr ? "Q (maintenir) : Vision\nF : Pas de phase"
                           : "Hold Q: Insight Vision\nF: Phase Step";
            }
            else if (h.GetComponent<Smash>() != null)
            {
                who = "TITAN";
                power = fr ? "F : Briser\nPousser : marcher contre une caisse"
                           : "F: Smash\nShove: walk into crates";
            }
        }

        string common = fr
            ? "ZQSD/WASD : bouger\nMaj : courir\nEspace : sauter\nE : interagir\nTab : changer de héros"
            : "WASD: move\nShift: run\nSpace: jump\nE: interact\nTab: swap hero";

        label.text = "<b>" + who + "</b>\n" + power + "\n\n" + common;
    }
}