using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string en;
    public string fr;
    TMP_Text label;

    void Awake() { label = GetComponent<TMP_Text>(); }

    void Update()
    {
        string s = GameSettings.French ? fr : en;
        if (label.text != s) label.text = s;
    }
}