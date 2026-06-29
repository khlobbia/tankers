using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AAA : MonoBehaviour
{ 
    public static bool GAMEOVER;
    public static bool LOST;
    public static float SCORE;
    public static int DAMAGE;
    public static bool playing;

    public static float master_vol;
    public static float music_vol;
    public static float sfx_vol;
    public static float mouse_sens;
    public static string username;

    public static List<String> owned_tanks;
    public static string compressed_owned_tanks;
    public static int coins;
    public static float time_til_coin;
    public static int level;
    public static int coin_message;
    public static bool markers_disabled;

    public static float total_time;
    public static float total_distance;
    public static int total_damage;

    public static float ach_cart;
    public static float ach_drive;
    public static int ach_tanks;
    public static int ach_infantry;

    public static int planes;

    public static int weather;


    private void Awake()
    {
        markers_disabled = false;
        GAMEOVER = false;
        LOST = false;
        SCORE = 0;
        DAMAGE = 0;
        playing = false;
        Time.timeScale = 1;
        read_data();
    }
    private void Start()
    {
        playing = false;
        if (SceneManager.GetActiveScene().name == "SampleScene")
        {
            playing = true;
        }
    }
    private void Update()
    {
        AudioListener.volume = master_vol;
        //Lightmapping.lightingSettings = new LightingSettings();
    }


    public static void write_data()
    {
        /*
        coins=0;
        time_til_coin=7*60;
        level=0;
        owned_tanks=new List<string>();
        ach_cart=0;
        ach_drive=0;
        ach_tanks=0;
        ach_infantry=0;
        */
        PlayerPrefs.SetFloat("master_vol", master_vol);
        PlayerPrefs.SetFloat("music_vol", music_vol);
        PlayerPrefs.SetFloat("sfx_vol", sfx_vol);
        PlayerPrefs.SetFloat("mouse_sens", mouse_sens);
        PlayerPrefs.SetString("username", username);
        compressed_owned_tanks = "";
        if (owned_tanks.Count == 0) compressed_owned_tanks += "Mk.Light,";
        for (int i = 0; i < owned_tanks.Count; i++)
        {
            compressed_owned_tanks += owned_tanks[i];
            compressed_owned_tanks += ",";
        }
        PlayerPrefs.SetString("compressed_owned_tanks", compressed_owned_tanks);
        PlayerPrefs.SetInt("coins", coins);
        PlayerPrefs.SetFloat("time_til_coin", time_til_coin);
        PlayerPrefs.SetInt("level", level);
        PlayerPrefs.SetInt("coin_message", coin_message);

        PlayerPrefs.SetFloat("total_time", total_time);
        PlayerPrefs.SetFloat("total_distance", total_distance);
        PlayerPrefs.SetInt("total_damage", total_damage);

        PlayerPrefs.SetFloat("ach_cart", ach_cart);
        PlayerPrefs.SetInt("ach_tanks", ach_tanks);
        PlayerPrefs.SetInt("ach_infantry", ach_infantry);

        PlayerPrefs.SetInt("planes", planes);

        PlayerPrefs.Save();
    }
    public static void read_data()
    {
        master_vol = PlayerPrefs.GetFloat("master_vol", 1);
        music_vol = PlayerPrefs.GetFloat("music_vol", 1);
        sfx_vol = PlayerPrefs.GetFloat("sfx_vol", 1);
        mouse_sens = PlayerPrefs.GetFloat("mouse_sens", 2);
        if (mouse_sens == 0) mouse_sens = 2;
        username = PlayerPrefs.GetString("username", "");
        compressed_owned_tanks = PlayerPrefs.GetString("compressed_owned_tanks", "Mk.Light,");
        owned_tanks = new List<string>();
        while (compressed_owned_tanks.Contains(','))
        {
            int next_comma = compressed_owned_tanks.IndexOf(',');
            //print("owneing " + compressed_owned_tanks.Substring(0, next_comma));
            owned_tanks.Add(compressed_owned_tanks.Substring(0, next_comma));
            if (compressed_owned_tanks.Length - next_comma <= 1)
            {
                compressed_owned_tanks = "";
            }
            else
            {
                compressed_owned_tanks = compressed_owned_tanks.Substring(next_comma + 1);
            }

        }
        coins = PlayerPrefs.GetInt("coins", 0);
        time_til_coin = PlayerPrefs.GetFloat("time_til_coin", 7 * 60);
        level = PlayerPrefs.GetInt("level", 0);
        coin_message = PlayerPrefs.GetInt("coin_message", 0);

        total_time = PlayerPrefs.GetFloat("total_time", 0);
        total_distance = PlayerPrefs.GetFloat("total_distance", 0);
        total_damage = PlayerPrefs.GetInt("total_damage", 0);

        ach_cart = PlayerPrefs.GetFloat("ach_cart",0);
        ach_drive = PlayerPrefs.GetFloat("total_distance",0);
        ach_tanks = PlayerPrefs.GetInt("ach_tanks",0);
        ach_infantry = PlayerPrefs.GetInt("ach_infantry",0);

        planes = PlayerPrefs.GetInt("planes", 0);

        //  ENABLE THIS CODE FOR INFINITE MONEY VER 
        /*
        coins = 99;
        username = "InfiniteMoney" + UnityEngine.Random.Range(100, 1000);
        if (!owned_tanks.Contains("Big Boomer")) owned_tanks.Add("Big Boomer");
        if (!owned_tanks.Contains("le slowster")) owned_tanks.Add("le slowster");
        if (!owned_tanks.Contains("le triangle L")) owned_tanks.Add("le triangle L");
        if (!owned_tanks.Contains("Batchat")) owned_tanks.Add("Batchat");
        if (!owned_tanks.Contains("Mk.I TD")) owned_tanks.Add("Mk.I TD");
        if (!owned_tanks.Contains("Turtle")) owned_tanks.Add("Turtle");
        //*/
        
        
    }

    private void OnApplicationQuit()
    {
        write_data();
    }

    public static void LEAVE()
    {
        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.CurrentRoom.IsVisible = false;
        PhotonNetwork.LeaveRoom();
        PhotonNetwork.Disconnect();
    }
}
