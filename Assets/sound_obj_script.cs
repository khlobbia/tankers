using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sound_obj_script : MonoBehaviour
{
    public AudioClip sound;
    public int min_distance;
    public bool isMusic;
    private AudioSource source;
    void Start()
    {
        source = GetComponent<AudioSource>();

        source.clip = sound;
        source.minDistance = min_distance;
        source.Play();
        if(isMusic){
            source.volume = AAA.music_vol;
        } else{
            source.volume = AAA.sfx_vol;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!source.isPlaying) Destroy(gameObject);
    }
}
