using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class hp_script : MonoBehaviour
{
    public float hp;
    public PhotonView view;

    private tank_label_ui label_ui;
    private tank_info_ui info_ui;

    [HideInInspector]public int last_dmg_from;
    [HideInInspector]public GameObject tank_last_dmg_from;//if not connected to multiplayer just keep track of the gameobject of who shot directly.

    private void Awake() {
        if(!view)view = GetComponent<PhotonView>();
        label_ui = GetComponentInChildren<tank_label_ui>();
        info_ui = GameObject.FindObjectOfType<tank_info_ui>();
    }



    [PunRPC]public void take_damage(int dmg, int viewid){
        if(hp>0 && hp < 9000)last_dmg_from = viewid;
        hp -= dmg;
        if(label_ui) label_ui.hath_taken_damage(dmg);
        if(GetComponent<tank_stats>()){
            tank_stats mystats = GetComponent<tank_stats>();
            if(
                mystats.GUNNER_CTRLS && mystats.GUNNER_CTRLS.activeSelf||
                mystats.DRIVER_CTRLS && mystats.DRIVER_CTRLS.activeSelf)
                {
                    TAKING_DAMAGE.TAKE_DAMAGE(dmg);
                    if(info_ui) info_ui.hath_taken_damage(dmg);
                }
        }
    }
    [PunRPC]public void take_damage(int dmg)
    {
        take_damage(dmg, -1);
    }

    [PunRPC]public void spawn_bullet_hole(string collider_name, Vector3 local_pos, Vector3 forward, float size){
        GameObject new_bullet_hole = Instantiate(Resources.Load<GameObject>("bullet hole"));
        new_bullet_hole.transform.localScale = Vector3.one * size;
        GameObject found_child = find_child(collider_name, gameObject);
        if (found_child)
        {
            new_bullet_hole.transform.parent = found_child.transform;
            new_bullet_hole.transform.forward = forward;
            new_bullet_hole.transform.localPosition = local_pos;
        }
        else
        {
            Destroy(new_bullet_hole);
        }
        
    }

    public GameObject find_child(string child_name, GameObject parent){
        Transform try_child = parent.transform.Find(child_name);
        if(try_child){
            return try_child.gameObject;
        }
        else {
            for(int i = 0; i < parent.transform.childCount; i++){
                if( find_child(child_name, parent.transform.GetChild(i).gameObject)) {
                    return find_child(child_name, parent.transform.GetChild(i).gameObject);
                }
            }
        }

        return null;
    }


    //gotta keep track of who this tank got shot by, so that the killcam can swoop to the killer. In offline mode, instead of using photonview's id to pass an int and find who it was, it directly sends the gameobject.
    public void offline_dmg_from(GameObject from)
    {
        if(hp>0 && hp < 9000)tank_last_dmg_from = from;
    }
}
