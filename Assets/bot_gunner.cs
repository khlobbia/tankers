using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class bot_gunner : MonoBehaviour
{
    public bool enemy;
    public bool target_infantry;
    public bool prioritize_infantry;//normally, the distance bias when comparing nearby infantry vs tank is 3x, so infantry have to be much nearer to be targeted (this is to prevent tanks/atguns from targeting the infantry that happens to be right next to a tank). However, if this is enabled, the bot will always target the closest enemy no matter what, meaning that if an infantryman is even slightly nearer than a tank, the infantryman will be targeted. 
    [HideInInspector]public gun_script gun;
    public GameObject targeting;
    public int re_search_time_max = 10; //max interval between searching for a new target. Default 10. Friendly AI turrets should be faster.
    [HideInInspector]public int max_range = 0;

    public float offset_right;
    public float offset_up;
    public bool long_range;

    void Start()
    {
        max_range = 300; //150 in fog?
        max_range = max_range * max_range;
        gun = GetComponent<gun_script>();
        //enemy = gun.bot;
        shoot_target();
        find_new_target();
        check_partial_cover();
    }

    // Update is called once per frame
    void Update()
    {
        aimat_taget();
        //shoot_target();
        //Debug.DrawRay(gun.shot_loc.transform.position, gun.shot_loc.transform.forward*1000);
        if (AAA.weather==1 || AAA.weather ==2)
        {
            max_range = 125*125;
        }
        else
        {
            max_range = 300*300;
        }
    }
    public void find_new_target(){

        if (!isNotMine() || !PhotonNetwork.IsConnected)
        {
            targeting = null;

            GameObject closest_target = null;
            float closest_dist = max_range;
            if (enemy)
            {
                for (int i = 0; i < enable_controls.FRIENDLY_TANKS.Count; i++)
                {
                    float looking_dist = Vector3.SqrMagnitude(transform.position - enable_controls.FRIENDLY_TANKS[i].transform.position);
                    if (looking_dist < closest_dist)
                    {
                        closest_dist = looking_dist;
                        closest_target = enable_controls.FRIENDLY_TANKS[i].gameObject;
                    }
                }
                if(target_infantry){
                    for (int i = 0; i < enable_controls.ALL_PEOPLE.Length; i++)
                    {
                        if (enable_controls.ALL_PEOPLE[i] && enable_controls.ALL_PEOPLE[i].friendly)
                        {
                            float looking_dist = Vector3.SqrMagnitude(transform.position - enable_controls.ALL_PEOPLE[i].transform.position);
                            if(!prioritize_infantry) looking_dist *= 3f;
                            if (looking_dist < closest_dist)
                            {
                                closest_dist = looking_dist;
                                closest_target = enable_controls.ALL_PEOPLE[i].gameObject;
                            }
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < enable_controls.RED_TANKS.Count; i++)
                {
                    float looking_dist = Vector3.SqrMagnitude(transform.position - enable_controls.RED_TANKS[i].transform.position);
                    if (looking_dist < closest_dist)
                    {
                        closest_dist = looking_dist;
                        closest_target = enable_controls.RED_TANKS[i].gameObject;
                    }
                }
                if(target_infantry){
                    for (int i = 0; i < enable_controls.ALL_PEOPLE.Length; i++)
                    {
                        if (enable_controls.ALL_PEOPLE[i] && !enable_controls.ALL_PEOPLE[i].friendly)
                        {
                            float looking_dist = Vector3.SqrMagnitude(transform.position - enable_controls.ALL_PEOPLE[i].transform.position);
                            if(!prioritize_infantry) looking_dist *= 3f;
                            if (looking_dist < closest_dist)
                            {
                                closest_dist = looking_dist;
                                closest_target = enable_controls.ALL_PEOPLE[i].gameObject;
                            }
                        }
                    }
                }
            }

            if (closest_target) targeting = closest_target.gameObject;
            if (targeting) check_partial_cover();
            long_range = false;
            if (targeting && closest_dist / max_range > 0.25f) long_range = true;//"long range" if target distance is at least half of the bot's max range
        }

        Invoke("find_new_target", Random.Range(re_search_time_max/2, re_search_time_max));
    }

    public void aimat_taget(){
        if(isNotMine() && PhotonNetwork.IsConnected)return;
        if(!targeting) return;
        if(offset_up==100)return;

        //Vector3 vertical_diff = Vector3.up * (targeting.transform.position.y - gun.transform.position.y)/20; //vertical diff because when the target is higher than the shooter, the shooter ends up shooting terrain (because the shot is a straight line to the target's center), so a slight offset when shooting up/down
        if (long_range)
        {
            //offset_right += Random.Range(-3, 3f);
            //offset_up += Random.Range(-2, 2f);
        }
        gun.AIM_AT = targeting.transform.position + (offset_right*gun.shot_loc.transform.right)+(offset_up*gun.shot_loc.transform.up);
        //print(""+offset_right+" "+offset_up);
    }
    public void shoot_target(){
        if(!isNotMine()||!PhotonNetwork.IsConnected) 
        {

            if(targeting && offset_up !=100){
                float le_dot = Vector3.Dot(gun.shot_loc.transform.forward, targeting.transform.position-gun.shot_loc.transform.position);
                if(le_dot>0){ //dont shoot if gun is over 90 degrees off target
                    gun.fire();
                }
            }
        }
        Invoke("shoot_target", gun.reload_time * Random.Range(1, 2f));
    }


    public bool isNotMine(){
        return !gun.turret_views[0].IsMine;
    }


    //shoots a ton of rays that are each slightly offset (relative to the shooter's perspective) and if the ray hits, adjusts aim acordingly
    public void check_partial_cover(){
        offset_up = 100;

        if(!isNotMine()||!PhotonNetwork.IsConnected){
            if(targeting){
                if(!raycast_offset(0, 0)){
                if(!raycast_offset(0, 0.5f)){
                if(!raycast_offset(0, 0.75f)){
                if(!raycast_offset(0, 1f)){
                if(!raycast_offset(0, 1.5f)){
                if(!raycast_offset(0.5f, 0)){
                if(!raycast_offset(1, 0)){
                if(!raycast_offset(1.5f, 0)){
                if(!raycast_offset(2, 0)){
                if(!raycast_offset(3, 0)){
                if(!raycast_offset(-0.5f, 0)){
                if(!raycast_offset(-1, 0)){
                if(!raycast_offset(-1.5f, 0)){
                if(!raycast_offset(-2, 0)){
                if(!raycast_offset(-3, 0)){
                }}}}}}}}}}}}}}}
            }

        }
        Invoke("check_partial_cover", Random.Range(1, 5f));
    }
    //shoots a ray towards the target with some offset (relative to the shooter's perspective), and checks if that hit them (to try hitting people that are partially in cover). Then sets the public offset_right & offset_up if it did hit.
    public bool raycast_offset(float right, float up){
        if(!targeting) return false;

        RaycastHit hit;
        bool didHit = Physics.Raycast(gun.shot_loc.transform.position, targeting.transform.position+(right*gun.shot_loc.transform.right)+(up*gun.shot_loc.transform.up) - gun.shot_loc.transform.position, out hit, Mathf.Sqrt(max_range));
        hp_script target_hp=null;
        person_script target_person = null;
        if (didHit)
        {
            target_hp = hit.transform.GetComponentInParent<hp_script>();
            if (!target_hp) target_hp = hit.transform.GetComponentInChildren<hp_script>();
            target_person = hit.transform.GetComponent<person_script>();

            if (target_hp) { offset_right = right * 1; offset_up = up * 1; }
            if (target_person) { offset_right = right * 1; offset_up = up * 1; }
        }

        if (target_person) return target_person;
        return target_hp;
    }
}
