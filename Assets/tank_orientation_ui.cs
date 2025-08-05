using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tank_orientation_ui : MonoBehaviour
{
    public GameObject cam;
    public GameObject main_tank;
    public GameObject turret;

    public GameObject ui_tank;
    public GameObject ui_turret;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float camy = cam.transform.eulerAngles.y;
        float tanky = main_tank.transform.eulerAngles.y;
        float turrety = turret.transform.eulerAngles.y;

        ui_tank.transform.rotation = Quaternion.Euler(0, 0, camy - tanky);
        ui_turret.transform.rotation = Quaternion.Euler(0, 0, camy - turrety);
    }
}
