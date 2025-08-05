using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class minimap_script : MonoBehaviour
{
    public GameObject the_cam;
    void Start()
    {
        the_cam.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.M))
        {
            the_cam.SetActive(true);
        }
        else
        {
            the_cam.SetActive(false);
        }
    }
}
