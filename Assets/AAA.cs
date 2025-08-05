using System;
using System.Collections;
using System.Collections.Generic;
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

    private void Awake()
    {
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
    private void Update() {
        AudioListener.volume = master_vol;
    }


    public static void write_data()
    {
        PlayerPrefs.SetFloat("master_vol", master_vol);
        PlayerPrefs.SetFloat("music_vol", music_vol);
        PlayerPrefs.SetFloat("sfx_vol", sfx_vol);
        PlayerPrefs.SetFloat("mouse_sens", mouse_sens);
        PlayerPrefs.SetString("username", username);
        compressed_owned_tanks = "";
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
        compressed_owned_tanks = PlayerPrefs.GetString("compressed_owned_tanks", "");
        owned_tanks = new List<string>();
        while (compressed_owned_tanks.Contains(','))
        {
            int next_comma = compressed_owned_tanks.IndexOf(',');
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
    }
    
    private void OnApplicationQuit() {
        write_data();
    }
}
