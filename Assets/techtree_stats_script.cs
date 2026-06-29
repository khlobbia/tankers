using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class techtree_stats_script : MonoBehaviour
{
    public tank_stats looking;
    public GameObject EVERYTHING;

    public Text tank_name;
    public Slider slider_firepower;
    public Slider slider_armor;
    public Slider slider_mobility;
    public Text extra_info;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void showhide_stats(tank_stats to_look)
    {
        if (!to_look)
        {
            EVERYTHING.SetActive(false);
            return;
        }
        looking = to_look;
        EVERYTHING.SetActive(true);

        tank_name.text = looking.TANK_NAME;

        slider_firepower.value = looking.display_firepower;
        slider_armor.value = looking.display_armor;
        slider_mobility.value = looking.display_mobility;

        gun_script looking_gun = find_gun(looking);

        extra_info.text = "";
        switch (looking.type)
        {
            case 0:
                extra_info.text += "Light Tank";
                break;
            case 1:
                extra_info.text += "Medium Tank";
                break;
            case 2:
                extra_info.text += "Two-Man Tank";
                break;
            case 3:
                extra_info.text += "Sniper Tank";
                break;
            case 4:
                extra_info.text += "Anti-Infantry Tank";
                break;
            case 5:
                extra_info.text += "?";
                break;
        }
        if (looking.tier != -1)
        {
            extra_info.text += "\t\tTier " + looking.tier;
        }
        else
        {
            extra_info.text += "\t\tSpecial Tier";
        }
        extra_info.text += "\n\n\tHP: " + looking.max_hp;
        extra_info.text += "\n\tDamage: " + looking_gun.damage;
        if (looking_gun.shots_per_burst > 1) extra_info.text += "x" + looking_gun.shots_per_burst;
        extra_info.text += " hp";
        extra_info.text += "\n\tPenetration: " + looking_gun.pen+" mm";
        extra_info.text += "\n\tReload: " + looking_gun.reload_time+" sec";
        if (looking_gun.reload_time != 1) extra_info.text += "s";
        extra_info.text += "\n\tDPS: " + Mathf.RoundToInt(looking_gun.damage * looking_gun.shots_per_burst / looking_gun.reload_time * 10) / 10f;
        extra_info.text += "\n\tInaccuracy: " + Mathf.RoundToInt(looking_gun.inaccuracy * 100);
        extra_info.text += "\n\tFront Armor: " + looking.display_armor+" mm";
        extra_info.text += "\n\tAcceleration: " + looking.acc;
        extra_info.text += "\n\tTop Speed: " + looking.max_speed;
        extra_info.text += "\n\n\"" + looking.description+"\"";
    }

    //look through all the existing guns and return the one with the highest damage (which is assumed to be the main cannon)
    public gun_script find_gun(tank_stats stats)
    {
        gun_script[] guns = stats.GetComponentsInChildren<gun_script>(true);
        gun_script maybe_gun = null;
        float max_dmg = 0;
        for (int i = 0; i < guns.Length; i++)
        {
            if (guns[i].damage > max_dmg)
            {
                max_dmg = guns[i].damage;
                maybe_gun = guns[i];
            }
        }
        return maybe_gun;
    }
}
