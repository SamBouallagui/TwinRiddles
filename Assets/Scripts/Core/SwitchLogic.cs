using UnityEngine;

public class SwitchLogic : MonoBehaviour
{
    public enum Op { All, Any }
    public Op op = Op.All;
    public Switch[] inputs;
    public Switch output;

    void Update()
    {
        if (output == null || inputs.Length == 0) return;
        bool all = true, any = false;
        foreach (Switch s in inputs)
        {
            if (s == null) continue;
            if (s.IsOn) any = true; else all = false;
        }
        output.SetOn(op == Op.All ? all : any);
    }
}