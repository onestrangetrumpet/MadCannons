using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonRotation : MonoBehaviour
{
    public float rotationSpeed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey("up"))
        {
            transform.Rotate(0, 0, rotationSpeed);
        }

        if (Input.GetKey("down"))
        {
            transform.Rotate(0, 0, -rotationSpeed);
        }
    }
}
