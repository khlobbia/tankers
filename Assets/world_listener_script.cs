using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class world_listener_script : MonoBehaviour
{
    public LayerMask layer_for_all_cams;
    public Camera this_cam;
    void Start()
    {
        if (!this_cam) this_cam = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Camera.main) return;
        transform.position = Camera.main.transform.position;
        transform.forward = Camera.main.transform.forward;
        this_cam.fieldOfView = Camera.main.fieldOfView;
        Camera.main.cullingMask = layer_for_all_cams;
    }
}
