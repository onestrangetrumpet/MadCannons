using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonballCount : MonoBehaviour
{
    public int ammo;

    public void AmmoFired()
    {
        ammo = ammo - 1;
    }

    
}
