using UnityEngine;

public class ActivateDisplays : MonoBehaviour
{
    void Start()
    {
        // Display 0 (main) is always active.
        if (Display.displays.Length > 1)
        {
            Display.displays[1].Activate(); // left mirror
        }

        if (Display.displays.Length > 2)
        {
            Display.displays[2].Activate(); // right mirror
        }
    }
}
