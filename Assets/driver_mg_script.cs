using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class driver_mg_script : MonoBehaviour
{
    public GameObject MG;
    
    public float angleInDegrees;
    public float updown;
    [HideInInspector]public float side_bounds;
    [HideInInspector]public float vertical_bounds;

    

    void Start()
    {
        side_bounds = 20;
        vertical_bounds = 20;


        angleInDegrees = 0;
        updown = 0;
    }

    // Update is called once per frame
    void Update()
    {
        aim();
        
    }

    public void aim()
    {
        if(!Input.GetKey(KeyCode.Mouse1))return;

        float side_input = Input.GetAxis("Mouse X");
        float vertical_input = -Input.GetAxis("Mouse Y");

       
        angleInDegrees += side_input;
        if(Mathf.Abs(angleInDegrees) > side_bounds)  angleInDegrees = Mathf.Sign(angleInDegrees) * side_bounds;
        
        updown += vertical_input;
        if(Mathf.Abs(updown) > side_bounds)  updown = Mathf.Sign(updown) * vertical_bounds;


        transform.localRotation = Quaternion.Euler(updown, angleInDegrees, 0);
        MG.transform.forward = Vector3.Lerp(MG.transform.forward, transform.forward, 0.1f);
        //MG.transform.forward = transform.forward;
    }



    
    


    
}
