using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafetyPinOutLine : MonoBehaviour
{
    public OutlineObject outline;
    public Extinguisher ex;

    private void Update()
    {
        outline.enabled = ex.heldingItem;
    }
}
