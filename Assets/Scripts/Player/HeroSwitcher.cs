using UnityEngine;

/// <summary>
/// Lets the player swap between the heroes with Tab.
/// Only the active hero receives input and the camera follows it.
/// (Level 4 needs this, so we build it right away.)
/// </summary>
public class HeroSwitcher : MonoBehaviour
{
    public ThirdPersonController[] heroes;
    public ThirdPersonCamera cam;
    public KeyCode switchKey = KeyCode.Tab;

    int active;

    void Start()
    {
        Apply(0);
    }

    void Update()
    {
        if (heroes == null || heroes.Length < 2) return;
        if (Input.GetKeyDown(switchKey)) Apply((active + 1) % heroes.Length);
    }

    void Apply(int index)
    {
        active = index;
        for (int i = 0; i < heroes.Length; i++)
            heroes[i].inputEnabled = (i == index);
        if (cam != null) cam.target = heroes[index].transform;
    }
}
