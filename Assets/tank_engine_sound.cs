using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tank_engine_sound : MonoBehaviour
{
    [HideInInspector] public AudioSource sound;
    [HideInInspector]public Rigidbody rb;
    [HideInInspector]public tank_stats stats;
    [HideInInspector]public tank_driving_script drive;
    private int max_speed;
    void Start()
    {
        sound = GetComponent<AudioSource>();
        sound.volume = 0.5f * AAA.sfx_vol;
        sound.pitch = 1;
        sound.minDistance = 5;

        rb = GetComponent<Rigidbody>();
        stats = GetComponent<tank_stats>();
        drive = GetComponentInChildren<tank_driving_script>(true);
        max_speed = (int)stats.max_speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (!drive) return;
        if (!drive.enabled || drive.side_input == 0 && drive.forward_input == 0) { sound.pitch = 1; return; }

        //pitch ranges from 0.75 to 1.25
        sound.pitch = 1 + (drive.vel.magnitude / max_speed - 0.5f) * 0.5f;
        sound.volume = 0.5f * AAA.sfx_vol;
    }
}
