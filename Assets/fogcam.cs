using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fogcam : MonoBehaviour
{
    public Transform following;
    public GameObject activate;
    void Start()
    {
        activate.SetActive(false);
        //Time.timeScale = 0.25f;
    }

    // Update is called once per frame
    void Update()
    {
        if (AAA.weather==1)
        {
            activate.SetActive(true);

            following = Camera.main.transform;

            //transform.position = Vector3.Lerp(transform.position, following.position, Time.deltaTime*10);
            transform.position = following.position;
            transform.forward = Vector3.Lerp(transform.forward, following.forward, Time.deltaTime*3);
            //print(Vector3.Dot(following.forward, transform.right));
            float dot = Vector3.Dot(following.forward, transform.right);

            //snap fog to camera if goes over 30 degrees difference 
            if(dot > 0.5f)
            {
                transform.forward = following.forward;
                Vector3 rot = transform.localEulerAngles;
                rot.y -= 30;
                transform.localEulerAngles = rot;
            } else if(dot < -0.5f)
            {
                transform.forward = following.forward;
                Vector3 rot = transform.localEulerAngles;
                rot.y += 30;
                transform.localEulerAngles = rot;
            }
        }
        else
        {
            activate.SetActive(false);
        }

    }
}
