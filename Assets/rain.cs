using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rain : MonoBehaviour
{
    public Transform following;
    public GameObject activate;
    void Start()
    {
        //activate.SetActive(false);
        //Time.timeScale = 0.25f;
    }
    void Update()
    {
        if (AAA.weather==3)
        {
            activate.SetActive(true);
            following = Camera.main.transform;
            transform.position = following.position;
        }
        else
        {
            activate.SetActive(false);
        }

    }
    
}
