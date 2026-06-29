using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class potion_timer_script : MonoBehaviour
{
    public int assigned_potion;
    public int type;//0 for timer text, 1 for icons in game menu
    public Text text;
    public Image img;
    void Start()
    {
        if (!text) text = GetComponent<Text>();
        if (!img) img = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        float time_left = 0;
        switch (assigned_potion)
        {
            case 0:
                time_left = potions_script.left_dmg;
                break;
            case 1:
                time_left = potions_script.left_firerate;
                break;
            case 2:
                time_left = potions_script.left_acc;
                break;
            case 3:
                time_left = potions_script.left_hp;
                break;
        }








        if (type == 0)
        {
            int timeInt = (int)time_left;
            text.text = "";
            if (timeInt < 600)
            {
                text.text += "0";
            }
            text.text += timeInt / 60 + ":";
            if (timeInt % 60 < 10)
            {
                text.text += "0";
            }
            text.text += timeInt % 60;
        }
        if (type == 1)
        {
            if (time_left > 0)
            {
                img.enabled = true;
            }
            else
            {
                img.enabled = false;
            }
        }

        

    }
}
