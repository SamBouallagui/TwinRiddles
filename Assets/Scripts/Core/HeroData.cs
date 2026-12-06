using UnityEngine;

/// <summary>
/// All the numbers and looks that define one hero (Seer or Titan).
/// It is a ScriptableObject: a data file stored in the project, not attached to a GameObject.
/// Later phases add the ability settings here.
/// </summary>
[CreateAssetMenu(fileName = "NewHero", menuName = "Twin Riddles/Hero Data")]
public class HeroData : ScriptableObject
{
    [Header("Identity")]
    public string displayName = "Hero";
    public string role = "";
    public Color hairColor = Color.black;
    public Color accentColor = Color.gray;
    public Texture2D faceTexture;
    public Texture2D portrait;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.4f;      // in metres
    public float turnSpeed = 720f;       // degrees per second
}
