using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bullet_hole_script : MonoBehaviour
{
    public bool face_player; //when an rpc gets sent to spawn the 
    void Start()
    {
        //Invoke("delete_thyself", 14.9f);
    }
    public void delete_thyself(){
        Destroy(gameObject);
    }

}
