using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class tank_info_ui : MonoBehaviour
{
    public enable_controls ctrls;
    public tank_stats looking_stats;

    public Slider hp_slider;
    public Image fill_hp_slider;
    public Text hp_text;
    public Text hp_lost_text;
    private int sustained_damage;
    void Start()
    {
        hp_lost_text.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        looking_stats = ctrls.stats;
        if(looking_stats)
        {
            do_hp_stuffs();
        }else{
            hp_slider.gameObject.SetActive(false);
            hp_text.enabled = false;
        }
    }

    public void do_hp_stuffs(){
        hp_slider.gameObject.SetActive(true);
        hp_text.enabled = true;
        
        hp_slider.maxValue = looking_stats.max_hp;
        //hp_slider.value = looking_stats.hp_counter.hp;
        hp_slider.value = Mathf.Lerp(hp_slider.value, looking_stats.hp_counter.hp, Time.deltaTime*3);
        if(looking_stats.hp_counter.hp>9000) hp_slider.value = 0;

        Color slider_col = new Color(0, 0, 0, 0.5f);
        slider_col.r = 1 - looking_stats.hp_counter.hp / looking_stats.max_hp;
        slider_col.g = looking_stats.hp_counter.hp / looking_stats.max_hp;
        fill_hp_slider.color = slider_col;


        hp_text.text = (int)looking_stats.hp_counter.hp + "/"+looking_stats.max_hp;
        if(looking_stats.hp_counter.hp>9000) hp_text.text = "";
    }

    public void hath_taken_damage(int dmg){
        CancelInvoke();
        Invoke("hide_dmg_text", 3);
        sustained_damage += dmg;
        hp_lost_text.text = "-"+sustained_damage;
    }
    public void hide_dmg_text(){ sustained_damage=0; hp_lost_text.text = "";}
}
