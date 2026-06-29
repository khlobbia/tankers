using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class potions_script : MonoBehaviour
{
    public GameObject buy_anim;
    public static float left_dmg;
    public static float left_firerate;
    public static float left_acc;
    public static float left_hp;

    private void Awake()
    {
        read_data();
        CancelInvoke();
        InvokeRepeating("write_data", 30, 30);
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (AAA.playing)
        {
            if (left_dmg > 0) left_dmg -= Time.deltaTime;
            if (left_firerate > 0) left_firerate -= Time.deltaTime;
            if (left_acc > 0) left_acc -= Time.deltaTime;
            if (left_hp > 0) left_hp -= Time.deltaTime;
        }
    }
    public void write_data()
    {
        PlayerPrefs.SetFloat("left_dmg", left_dmg);
        PlayerPrefs.SetFloat("left_firerate", left_firerate);
        PlayerPrefs.SetFloat("left_acc", left_acc);
        PlayerPrefs.SetFloat("left_hp", left_hp);
        PlayerPrefs.Save();
    }
    public void read_data()
    {
        left_dmg = PlayerPrefs.GetFloat("left_dmg", 0);
        left_firerate = PlayerPrefs.GetFloat("left_firerate", 0);
        left_acc = PlayerPrefs.GetFloat("left_acc", 0);
        left_hp = PlayerPrefs.GetFloat("left_hp", 0);
    }
    private void OnApplicationQuit()
    {
        write_data();
    }

    public void try_buy_potion(int type)
    {
        switch (type)
        {
            case 0:
                if (AAA.coins >= 1 && left_dmg < 600)
                {
                    AAA.coins -= 1;
                    buy_anim.SetActive(true);
                    left_dmg = 600;
                    AAA.write_data();
                    write_data();
                }
                break;
            case 1:
                if (AAA.coins >= 1 && left_firerate < 600)
                {
                    AAA.coins -= 1;
                    buy_anim.SetActive(true);
                    left_firerate = 600;
                    AAA.write_data();
                    write_data();
                }
                break;
            case 2:
                if (AAA.coins >= 1 && left_acc < 600)
                {
                    AAA.coins -= 1;
                    buy_anim.SetActive(true);
                    left_acc = 600;
                    AAA.write_data();
                    write_data();
                }
                break;
            case 3:
                if (AAA.coins >= 1 && left_hp < 600)
                {
                    AAA.coins -= 1;
                    buy_anim.SetActive(true);
                    left_hp = 600;
                    AAA.write_data();
                    write_data();
                }
                break;
        }
    }
}
