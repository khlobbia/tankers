using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class tank_label_ui : MonoBehaviour
{
    public tank_stats stats;
    public Text text_tankname;
    public Text text_username;
    public Text text_hp;
    public Slider slider_hp;
    public Image fill_hp;
    public Image bg_fill;
    public Text lost_hp_text;
    public Outline lost_hp_outline;
    [HideInInspector]public int sustained_damage;
    private int oghp;
    private Camera cam;
    public GameObject allobjs;
    private int frame;

    //public static float smallest_cam_angle;//between all tanks, the smallest angle from the player's cam to the tank (basically which tank is the player looking at)
    private static tank_label_ui current_smallest_cam_angle; //currently the winner/highscore of the above variable
    private static tank_label_ui enemy_current_smallest_cam_angle;
    private static float focused_ally_dist;
    private static float focused_enemy_dist;
    [HideInInspector]public float myangle;
    private Canvas canvas;

    private void Awake() {
        if(!stats) stats = GetComponentInParent<tank_stats>();
        oghp = stats.max_hp;
        text_tankname.text = stats.TANK_NAME;
        text_hp.text = ""+oghp;
        //text_username.text = AAA.username;
        text_username.text = "";
        slider_hp.maxValue = oghp;
        slider_hp.value = oghp;
        lost_hp_text.text = "";
        frame  = 0;
        current_smallest_cam_angle = this;
        if(stats.bot)enemy_current_smallest_cam_angle=this;
        if(stats.enemy) text_tankname.color = new Color(0.75f, 0, 0);
        canvas = GetComponent<Canvas>();
    }

    // Update is called once per frame
    void Update()
    {
        text_username.text = stats.DRIVER_USERNAME;

        frame++;
        if(frame!=2){
            if(!cam)return;
            myangle = Vector3.Angle(cam.transform.forward, stats.transform.position - cam.transform.position);
            if(myangle<current_smallest_cam_angle.myangle) current_smallest_cam_angle = this; 
            if(stats.bot && myangle < enemy_current_smallest_cam_angle.myangle) enemy_current_smallest_cam_angle = this;
            return;}
        else{frame=0;}

        cam = Camera.main;

        //if the ui is behind the player camera/screen then hide it
        //or if the tank is ded
        //or if the player is currently driving it
        Vector3 pos_diff = stats.transform.position - cam.transform.position;
        float dist = pos_diff.sqrMagnitude;
        

        if(dist < Vector3.SqrMagnitude(stats.transform.position - cam.transform.position - cam.transform.forward*0.1f)
            ||stats.hp_counter.hp>=9000
            ||stats.DRIVER_CTRLS&&stats.DRIVER_CTRLS.activeSelf
            ||stats.GUNNER_CTRLS&&stats.GUNNER_CTRLS.activeSelf
            ||AAA.markers_disabled)
            {
            allobjs.SetActive(false);
            return;
        }else{
            allobjs.SetActive(true);
        }
        Vector2 newpos = cam.WorldToScreenPoint(stats.transform.position + Vector3.up * 1 + Vector3.up * Vector3.Distance(cam.transform.position, stats.transform.position)*0.05f * cam.fieldOfView/60);
        //allobjs.transform.position = newpos;
        allobjs.transform.position = Vector3.Lerp(allobjs.transform.position, newpos, Time.deltaTime*25);
        
        /*text_hp.transform.position = newpos;
        text_tankname.transform.position = newpos;
        text_username.transform.position = newpos;
        slider_hp.transform.position = newpos;*/

        text_hp.text = ""+stats.hp_counter.hp;
        //slider_hp.value = stats.hp_counter.hp;
        slider_hp.value = Mathf.Lerp(slider_hp.value, stats.hp_counter.hp, Time.deltaTime*3);
        Color newcol = new Color((1-(stats.hp_counter.hp/stats.max_hp))*0.75f, (stats.hp_counter.hp/stats.max_hp)*0.75f, 0, 1);
        fill_hp.color = newcol;

        set_all_opacities();
    }


    public void set_all_opacities(){
        float opacity_mult=1;
        //find distance from player and angle of the player facing away from this tank
        float dist = Vector3.SqrMagnitude(cam.transform.position - stats.transform.position);
        //float angle = Vector3.Angle(cam.transform.forward, stats.transform.position - cam.transform.position);

        dist /= 100000;
        Mathf.Clamp01(dist);
        dist *= 1;

        /*angle /= 5;
        Mathf.Clamp01(angle);
        angle *=0.5f;*/

        opacity_mult = 0.125f - dist;
        //all unfocused tanks are backmost layer, and of the currently focused ally and red tank, the closer one is on the frontmost layer
        canvas.sortingOrder=-5;
        set_focused_dists();
        if(current_smallest_cam_angle==this)
        { 
            opacity_mult = 1; 
            canvas.sortingOrder=-4;
            if(focused_ally_dist <= focused_enemy_dist) canvas.sortingOrder = -3;
        }
        if(enemy_current_smallest_cam_angle==this)
        { 
            opacity_mult = 1; 
            canvas.sortingOrder=-4;
            if(focused_enemy_dist <= focused_ally_dist) canvas.sortingOrder = -3;
        }

        text_hp.color = new Color(text_hp.color.r, text_hp.color.g, text_hp.color.b, opacity_mult);
        text_tankname.color = new Color(text_tankname.color.r, text_tankname.color.g, text_tankname.color.b, opacity_mult);
        text_username.color = new Color(text_username.color.r, text_username.color.g, text_username.color.b, opacity_mult);
        fill_hp.color = new Color(fill_hp.color.r, fill_hp.color.g, fill_hp.color.b, opacity_mult);
        bg_fill.color = new Color(bg_fill.color.r, bg_fill.color.g, bg_fill.color.b, opacity_mult*0.5f);
        lost_hp_text.color = new Color(lost_hp_text.color.r, lost_hp_text.color.g, lost_hp_text.color.b, opacity_mult*4);
        lost_hp_outline.effectColor = new Color(lost_hp_outline.effectColor.r, lost_hp_outline.effectColor.g, lost_hp_outline.effectColor.b, opacity_mult*4);
    }
    public void set_focused_dists(){
        if(current_smallest_cam_angle==this) focused_ally_dist = Vector3.SqrMagnitude(cam.transform.position - stats.transform.position);
        if(enemy_current_smallest_cam_angle==this) focused_enemy_dist = Vector3.SqrMagnitude(cam.transform.position - stats.transform.position);
    }


    public void hath_taken_damage(int dmg){
        CancelInvoke();
        Invoke("hide_dmg_text", 3);
        sustained_damage += dmg;
        lost_hp_text.text = "-"+sustained_damage;
    }
    public void hide_dmg_text(){ sustained_damage=0; lost_hp_text.text = "";}
}
