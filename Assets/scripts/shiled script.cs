using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shiledscript : MonoBehaviour
{


    public GameObject shieldVisual;   // child object shown while shielded
    private bool hasShield = false;

    void Start()
    {
        SetShield(false);
    }

    public void GrantShield()
    {
        hasShield = true;
        SetShield(true);
    }

    // Returns true if the shield absorbed the hit
    public bool TryBlockHit()
    {
        if (!hasShield) return false;

        hasShield = false;
        SetShield(false);
        return true;
    }

    void SetShield(bool on)
    {
        if (shieldVisual != null) shieldVisual.SetActive(on);
    }

    // Lets you test from the Inspector: right-click the component header > Test Grant Shield
    [ContextMenu("Test Grant Shield")]
    void TestGrantShield()
    {
        GrantShield();
    }
}

