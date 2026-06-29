using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class tank_select_button : MonoBehaviour
{
    public enable_controls controls;
    public tank_stats assigned_tank;
    public string assigned_tank_name;
    public UnityEngine.UI.Image[] seat_imgs;
    public bool isSpawner;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void clicked(){
        if (isSpawner)
        {
            controls.spawn_new_tank(assigned_tank_name);
        }
        else
        {
            controls.set_new_tank(assigned_tank);
        }
        
    }
}
