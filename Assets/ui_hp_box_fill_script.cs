using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ui_hp_box_fill_script : MonoBehaviour
{
    [HideInInspector]public Image pic;
    [HideInInspector]public tank_stats stats;
    [HideInInspector]public int og_hp;
    private void Awake() {
        pic = GetComponent<Image>();
        stats = GetComponentInParent<tank_stats>();
        og_hp = stats.max_hp;
    }

    // Update is called once per frame
    void Update()
    {
        float hpp = stats.hp_counter.hp / og_hp;

        Color newcol = new Color(0, 0, 0, 0.5f);
        newcol.r = 1- hpp;
        newcol.g = hpp;
        
        pic.color = newcol;
    }
}
