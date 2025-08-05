using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class marker_script : MonoBehaviour
{
    public Camera cam;
    public Vector3 ogsize;
    void Start()
    {
        ogsize = transform.localScale;
        if (PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.Name == "sandbox")
        {
            Destroy(gameObject);
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        cam = Camera.main;
        if (cam && (cam.fieldOfView == 60 || cam.fieldOfView==80))
        {
            transform.forward = cam.transform.forward;
            float dist_cam = Vector3.Distance(transform.position, cam.transform.position) * 0.1f;
            transform.localScale = new Vector3(ogsize.x * dist_cam, ogsize.y * dist_cam, ogsize.z);
        }
        else
        {
            transform.localScale = Vector3.zero;
        }
    }
}
