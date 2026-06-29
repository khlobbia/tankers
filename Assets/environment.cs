using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class environment : MonoBehaviourPunCallbacks
{
    public PhotonView view;
    public Light light;
    public Image fadeimg;

    public Material skybox_day;
    public Material skybox_night;
    public Material skybox_cloudy;

    public AudioSource sound;
    public AudioClip[] ambience_clips;

    public float fade_timer;
    public bool inout_fade;

    void Start()
    {
        if(!view) view = GetComponent<PhotonView>();
        if(!light) light = GetComponent<Light>();
        if(!fadeimg) fadeimg = GetComponentInChildren<Image>();
        fadeimg.enabled = false;
        //nighttime();
        daytime();

        if(Random.Range(0, 4) == 0)
        {
            try_change_weather();
        }
        else
        {
            Invoke("try_change_weather",Random.Range(180, 350));
            //Invoke("try_change_weather",Random.Range(5, 10));
        }
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            AAA.weather++;
            if(AAA.weather> 3 ) AAA.weather=0;
            to_weather(AAA.weather);
        }*/
        //sound.volume = AAA.sfx_vol;

        fading();
        if(AAA.GAMEOVER) {sound.volume = 0;}
        fade_timer+= Time.deltaTime;
    }


    public void try_change_weather()
    {
        if(!PhotonNetwork.IsConnected || PhotonNetwork.IsConnected && PhotonNetwork.IsMasterClient)
        {
            int to = 0;
            if (AAA.weather == 0 && Random.Range(0, 2)%2==0) //if there is not already weather, and 50% chance, then activate random weather. (if  there is already weather, it becomes sunny again)
            {
                to = Random.Range(1, 4);
            }

            if(AAA.weather!= to)
            {
                to_weather(to);
                if(PhotonNetwork.IsConnected)view.RPC("to_weather", RpcTarget.OthersBuffered, to);
            }
        }
        Invoke("try_change_weather", Random.Range(240, 350));
        //Invoke("try_change_weather",Random.Range(5, 10));
    }


    [PunRPC]public void to_weather(int to)
    {
        fadeimg.color = new Color(0, 0, 0, 0);
        inout_fade = true;
        fade_timer = 0;
        fadeimg.enabled = true;

        switch (to)
        {
            case 0:
                Invoke("daytime", 1);
                break;
            case 1:
                Invoke("fog", 1);
                break;
            case 2:
                Invoke("nighttime", 1);
                break;
            case 3:
                Invoke("raintime", 1);
                break;
        }

        Invoke("fadeout", 1);
    }

    public void daytime()
    {
        AAA.weather=0;
        RenderSettings.skybox = skybox_day;
        RenderSettings.ambientIntensity = 1;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.reflectionIntensity = 0.35f;
        light.intensity = 1;
        light.enabled = true;

        DynamicGI.UpdateEnvironment();
        Invoke("e", 1);
    }
    public void fog()
    {
        AAA.weather=1;
        RenderSettings.skybox = skybox_cloudy;
        RenderSettings.ambientIntensity = 1;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.reflectionIntensity = 0.35f;
        light.intensity = 1;
        light.enabled = true;

        DynamicGI.UpdateEnvironment();
        Invoke("e", 1);
    }
    public void nighttime()
    {
        AAA.weather = 2;
        RenderSettings.skybox = skybox_night;
        RenderSettings.ambientIntensity = 3f;
        RenderSettings.reflectionIntensity = 1;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
        light.intensity = 0.15f;
        light.enabled = true;
        
        DynamicGI.UpdateEnvironment();
        Invoke("e", 1);
    }
    public void raintime()
    {
        AAA.weather=3;
        RenderSettings.skybox = skybox_cloudy;
        RenderSettings.ambientIntensity = 1;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.reflectionIntensity = 0.35f;
        light.intensity = 0.5f;
        light.enabled = true;

        DynamicGI.UpdateEnvironment();
        Invoke("e", 1);
    }
    public void e()
    {
        DynamicGI.UpdateEnvironment();
    }




    public void fadeout()
    {
        sound.volume = 0;
        sound.clip = ambience_clips[AAA.weather];
        sound.Play();
        inout_fade = false;
        fade_timer = 0;
    }
    public void fading()
    {
        if (inout_fade)
        {
            fadeimg.color = new Color(0, 0, 0, fadeimg.color.a + Time.deltaTime*1.2f);
            sound.volume -= Time.deltaTime * AAA.sfx_vol;
            if(fade_timer < 1) fadeimg. enabled = true;
            if(fade_timer > 1) fadeimg.color = Color.black;
        }
        else
        {
            fadeimg.color = new Color(0, 0, 0, fadeimg.color.a - Time.deltaTime / 3);
            sound.volume += Time.deltaTime * AAA.sfx_vol / 3;
            if(fade_timer > 3) {
                sound.volume = AAA.sfx_vol;
                fadeimg.enabled = false;
            }
        }
    }
}
