using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HIT_MARKER : MonoBehaviour
{
    [HideInInspector] public static Image pic;
    [HideInInspector]public static AudioSource sound;
    void Start()
    {
        pic = GetComponent<Image>();
        sound = GetComponent<AudioSource>();

        pic.enabled = false;
    }

    public static void PLAY(){
        pic.enabled = true;
        pic.color = Color.white;
        sound.volume = AAA.sfx_vol;
        sound.Play();
        GameObject.FindGameObjectWithTag("HIT MARKER").GetComponent<HIT_MARKER>().Invoke("hide_marker", 0.1f);
    }
    public static void BOUNCE_PLAY(){
        pic.enabled = true;
        pic.color = Color.black;
        //sound.Play();
        GameObject.FindGameObjectWithTag("HIT MARKER").GetComponent<HIT_MARKER>().Invoke("hide_marker", 0.25f);
    }
    public void hide_marker(){
        pic.enabled = false;
    }
}
