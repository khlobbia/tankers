using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class christmas_tree : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int month = System.DateTime.Now.Month;
        int day = System.DateTime.Now.Day;
        if (month != 12)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
