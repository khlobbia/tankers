using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tree : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject);
        if(Random.Range(0, 3) != 0)
        {
            Destroy(gameObject);
        }
        Destroy(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
