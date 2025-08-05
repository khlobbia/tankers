using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class crosshair_ui : MonoBehaviour
{
    [HideInInspector]public Canvas canvas;
    public GameObject real_crosshair;
    public GameObject fake_crosshair;
    public GameObject ref_gun;
    public GameObject cam;
    public gun_script gun;

    [HideInInspector]public float current_bloom;

    void Start()
    {
        canvas = GetComponent<Canvas>();
        current_bloom = 0;
    }

    // Update is called once per frame
    void Update()
    {
        canvas.worldCamera = Camera.current;

        set_crosshair_pos(real_crosshair);
        if(fake_crosshair)set_crosshair_pos(fake_crosshair, 1000);

        current_bloom -= current_bloom * 10 * Time.deltaTime;
    }

    public void bloom(){
        current_bloom = 1;
    }

    public void set_crosshair_pos(GameObject crosshair, float dist){
        RaycastHit hit;
        bool didHit = Physics.Raycast(ref_gun.transform.position, ref_gun.transform.forward, out hit, 1000);
        float crosshair_dist=1000;
        if(didHit)crosshair_dist = hit.distance;
        //float crosshair_dist = dist;

        crosshair.transform.position = ref_gun.transform.position + ref_gun.transform.forward*crosshair_dist;
        crosshair.transform.forward = cam.transform.forward;
        crosshair.transform.localScale = Vector3.one * crosshair_dist*0.01f * gun.guncam.fieldOfView / gun.ogfov;
    }
    public void set_crosshair_pos(GameObject crosshair){
        RaycastHit hit;
        bool didHit = Physics.Raycast(ref_gun.transform.position, ref_gun.transform.forward, out hit, 1000);
        float crosshair_dist=1000;
        if(didHit)crosshair_dist = hit.distance;

        crosshair.transform.position = ref_gun.transform.position + ref_gun.transform.forward*crosshair_dist;
        crosshair.transform.forward = cam.transform.forward;
        crosshair.transform.localScale = Vector3.one * crosshair_dist * Mathf.Tan(gun.current_inaccuracy * Mathf.Deg2Rad) * (current_bloom+1);
    }
}
