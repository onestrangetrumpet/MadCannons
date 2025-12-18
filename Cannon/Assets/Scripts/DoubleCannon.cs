using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleCannon : MonoBehaviour
{
    public GameObject projectileObject;
    public CannonballCount CannonballCount;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (CannonballCount.ammo>0)
        {
            if (Input.GetKeyDown("space") && Input.GetKey(KeyCode.LeftShift))
            {
                Instantiate(projectileObject, transform.position + new Vector3(0, 0.5f, 0), transform.rotation);
            } 
        }
        
    }
}
