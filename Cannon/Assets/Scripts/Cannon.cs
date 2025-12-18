using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Cannon : MonoBehaviour
{
    public GameObject projectileObject;
    public ParticleSystem cannonSparks;
    public CannonballCount CannonballCount;
    public TextMeshProUGUI ammoText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ammoText.text = "Ammo: " + CannonballCount.ammo.ToString();

        if (CannonballCount.ammo>0)
        {
           if (Input.GetKeyDown("space"))
            {
                cannonSparks.Play();
                CannonballCount.AmmoFired();
                Instantiate(projectileObject, transform.position, transform.rotation);
            }   
        }
                   
    }
}
