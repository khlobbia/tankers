using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class spectator_cam_script : MonoBehaviour
{
    [HideInInspector]public float angleInDegrees;
    [HideInInspector]public float updown;
    [HideInInspector]public GameObject spectating_tank;
    public enable_controls enblctrls;

    private void OnEnable() {
        spectating_tank = null;
        if(!enblctrls) enblctrls = GameObject.Find("enable contorls").GetComponent<enable_controls>();
    }

    // Update is called once per frame
    void Update()
    {
        set_rot();
        set_pos();
    }

    public void set_rot(){

        if(!Input.GetKey(KeyCode.Mouse1) && !Input.GetKey(KeyCode.Mouse0)) return;

        float inputx = Input.GetAxis("Mouse X") *AAA.mouse_sens;
        float inputy = Input.GetAxis("Mouse Y") * AAA.mouse_sens;

        updown += inputy;
        if(Mathf.Abs(updown)>90) updown = 90 * Mathf.Sign(updown);
        angleInDegrees += inputx;

        transform.rotation = Quaternion.Euler(-updown, angleInDegrees, 0);
    }

    public void set_pos(){
        if(!spectating_tank){
            angleInDegrees = 0;
            updown = 0;
            transform.rotation = Quaternion.Euler(0, 0, 0);

            Vector3 topos = Vector3.zero;
            switch (enblctrls.spawn)
            {
                case 0:
                    topos = new Vector3(0, 11.77f, -26.8f);
                    break;
                case 1:
                    topos = new Vector3(-175, 25f, 220f);
                    break;
                case 2:
                    topos = new Vector3(325, 65f, 300f);
                    break;
                case 3:
                    topos = new Vector3(25, 35f, -150);
                    break;
            }
            transform.position = Vector3.Lerp(transform.position, topos, Time.deltaTime * 5);
        }else{


            Vector3 goal_pos = spectating_tank.transform.position;

            transform.position = Vector3.Lerp(transform.position, goal_pos - transform.forward * 5, Time.deltaTime * 5);
            //transform.position -= transform.forward * 5;
        }
    }
}
