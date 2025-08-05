using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TAKING_DAMAGE : MonoBehaviour
{
    public static Image pic;
    public static AudioSource sound;
    public static AudioClip sfx_damage;
    public static AudioClip sfx_bounce;
    public AudioClip local_clip_damage;public AudioClip local_clip_bounce;

    void Start()
    {
        pic = GameObject.FindObjectOfType<TAKING_DAMAGE>().GetComponent<Image>();
        sound = GameObject.FindObjectOfType<TAKING_DAMAGE>().GetComponent<AudioSource>();
        pic.enabled = false;

        sfx_damage = local_clip_damage;
    }

    private void Update() {
        if(pic.enabled){
            Color newcol = pic.color;
            newcol.a -= Time.deltaTime * 2;
            pic.color = newcol;

            if(newcol.a<=0) pic.enabled = false;
        }
    }

    public static void TAKE_DAMAGE(float dmg){
        pic.enabled = true;
        pic.color = Color.white;
        sound.clip = sfx_damage;
        sound.volume = Mathf.Max(dmg, 7) / 35;
        sound.volume *= AAA.sfx_vol;
        sound.Play();
    }
    public static void TAKE_BOUNCE(float dmg){
        pic.enabled = true;
        pic.color = Color.black;
        sound.clip = sfx_bounce;
        sound.volume = Mathf.Max(dmg, 7) / 35;
        sound.volume *= AAA.sfx_vol;
        sound.Play();
    }
}
