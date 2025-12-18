using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannonball : MonoBehaviour
{
    public Rigidbody2D CBrigidbody;
    public float speed;
    // Start is called before the first frame update
    void Start()
    {
       CBrigidbody.AddForce(transform.right * speed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}