using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public LevelManager LevelManager;
    public ParticleSystem cannonSparks;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y <-3.2)
        {
            LevelManager.EnemyDestroyed();
            Destroy(gameObject);
            
        }
    }
}
