using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class techtree_buy_script : MonoBehaviour
{
    public tank_stats looking;
    public AudioSource sound;
    public Text text;
    public Button button;
    public GameObject anim;
    void Start()
    {
        if (!text) text = GetComponentInChildren<Text>();
        if (!button) button = GetComponent<Button>();
        if (!anim) anim = FindAnyObjectByType<buy_tank_animation>().gameObject;
        anim.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void set_tank(tank_stats newlooking)
    {
        looking = newlooking;
        if (AAA.owned_tanks.Contains(looking.TANK_NAME))
        {
            button.enabled = false;
            text.text = "OWNED";
        }
        else
        {
            button.enabled = true;
            int price = 1;
            //if (looking.tier == 3) price = 2;
            price=looking.tier;
            text.text = "BUY (" + price + " COIN";
            if (price>1) text.text += "S";
            text.text += ")";
        }

    }
    public void try_buy_tank()
    {
        int price = 1;
        //if (looking.tier == 3) price = 2;
        price = looking.tier;

        if (AAA.coins >= price)
        {
            sound.volume = AAA.sfx_vol;
            sound.Play();
            AAA.coins -= price;
            AAA.owned_tanks.Add(looking.TANK_NAME);
            AAA.write_data();
            AAA.read_data();
            anim.SetActive(true);
            set_tank(looking);
        }
    }
}
