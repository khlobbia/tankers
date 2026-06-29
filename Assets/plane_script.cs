using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class plane_script : MonoBehaviour
{
    public tank_stats stats;
    public GameObject[] prop;
    [HideInInspector]public float prop_angle;
    public Camera cam;
    public Rigidbody rb;

    public Vector3 vel;
    public float zangle;
    public AudioSource engine;
    void Start()
    {
        if(!stats) stats = transform.parent.GetComponentInChildren<tank_stats>();
        if(!cam) cam = transform.parent.GetComponentInChildren<Camera>();
        if(!rb) rb = transform.parent.GetComponentInChildren<Rigidbody>();

        if(engine) engine.volume = 0.25f * AAA.sfx_vol;
        if(engine) engine.Play();
    }
    private void OnEnable() {
        if(engine) engine.Play();
    }

    // Update is called once per frame
    void Update()
    {
        spin_prop();

        movement();

        if(stats.transform.position.y < -3 && !stats.isDestroyed)
        {
            stats.hp_counter.hp -= 100;
        }

        if(engine) engine.volume = 0.25f * AAA.sfx_vol;
    }

    public void spin_prop()
    {
        prop_angle += 360*3 * Time.deltaTime;
        if(prop_angle>360) prop_angle-=360;

        for(int i = 0; i < prop.Length; i++)
        {
            prop[i].transform.localEulerAngles = new Vector3(0, 0, prop_angle * ((i%2*2)-1));
        }
    }

    public void movement()
    {
        if(stats.isDestroyed) return;

        rb.AddForce(Vector3.up * rb.mass * 10);

        vel += stats.transform.forward * stats.acc * Time.deltaTime;
        if(vel.magnitude > stats.max_speed) vel = vel.normalized * stats.max_speed;
        stats.transform.position += vel * Time.deltaTime;

        Vector3 smoothed = Vector3.Lerp(stats.transform.forward, cam.transform.forward, Time.deltaTime*stats.traverse_speed);
        stats.transform.forward = smoothed;
        //stats.transform.forward = Vector3.RotateTowards(stats.transform.forward, smoothed, Mathf.Deg2Rad * 22.5f * stats.traverse_speed * Time.deltaTime, 100);

        Vector3 rot = stats.transform.localEulerAngles;
        zangle = Mathf.Lerp(zangle, 180 * -Vector3.Dot(cam.transform.forward, stats.transform.right) * (Vector3.Dot(cam.transform.forward, stats.transform.up) - 0.5f) / -0.25f, Time.deltaTime*stats.traverse_speed);
        rot.z = zangle;
        stats.transform.localEulerAngles = rot;
        //print((Vector3.Dot(cam.transform.forward, stats.transform.up) - 0.5f) / -0.25f);
    }
}
