using UnityEngine;

public class OrderLock : MonoBehaviour
{
    public Switch[] inOrder;
    public Switch output;

    int next;
    bool solved;
    bool[] seen;

    void Start() { seen = new bool[inOrder.Length]; }

    void Update()
    {
        if (solved) return;

        for (int i = 0; i < inOrder.Length; i++)
        {
            if (!inOrder[i].IsOn) { seen[i] = false; continue; }
            if (seen[i]) continue;

            seen[i] = true;
            if (i == next)
            {
                next++;
                if (next >= inOrder.Length) { solved = true; output.SetOn(true); }
            }
            else
            {
                ResetAll();
                return;
            }
        }
    }

    void ResetAll()
    {
        next = 0;
        for (int i = 0; i < inOrder.Length; i++)
        {
            seen[i] = false;
            inOrder[i].SetOn(false);
        }
    }
}