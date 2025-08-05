using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class waypoint_contact : MonoBehaviour
{
    public Vector3 waypoint_pos;
    public bool colliding;
    void Start()
    {
        waypoint_pos = transform.position;
    }

    private void OnEnable() {
        colliding = false;
        Invoke("disable_this", Time.fixedDeltaTime*2);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = waypoint_pos;
    }
    /*private void OnTriggerStay(Collider other) {
        if(other.GetComponent<Terrain>()) return;
        colliding = true;
    }
    private void OnTriggerExit(Collider other) {
        colliding = false;
    }*/

    private void OnTriggerEnter(Collider other) {
        //ignore/ allow waypoints on terrain
        if(other.GetComponent<Terrain>())return;
        if(other.gameObject.layer == LayerMask.NameToLayer("ARMOR"))return;
        if(other.gameObject.layer == LayerMask.NameToLayer("Ignore Raycast"))return;
        colliding = true;
        enabled = false;
    }

    public void disable_this(){
        enabled = false;
    }
}
