using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class bullet_script : MonoBehaviour
{
    public float damage;
    public float pen;

    public GameObject bang;
    public bool isFake;

    public Vector3 start_pos;
    public Vector3 end_pos;
    public float trail_size;

    public LineRenderer line;
    [HideInInspector]public float linealpha;
    [HideInInspector]public float grayness;
    public bool play_hitsound;
    [HideInInspector]public int shooter;
    [HideInInspector]public GameObject tank_shooter; //if playing offline then just send the entire enemy game object to keep track of who shot

    void Start()
    {
        Invoke("delete_this", 1);
        if(!line)line = GetComponent<LineRenderer>();
        start_pos = transform.position;
        linealpha = 0.75f;
        
        if (trail_size == 0) trail_size = 0.1f; //deafault value if this is a fake bulet

        //the shooting client dont wanna see the fake bullet. make it transparent on this side;
        if (isFake && GetComponent<PhotonView>().IsMine)
        {
            linealpha = 0;
            return;
        }
        
        


        

        RaycastHit hit;
        bool didHit = Physics.Raycast(transform.position, transform.forward, out hit, 10000);
        if(didHit && hit.collider && hit.collider.GetComponent<armor>()) 
        {
            end_pos = hit.point;
            float penangle = Vector3.Angle(hit.normal, -transform.forward);
            float relative_thickness = hit.collider.GetComponent<armor>().thickness / Mathf.Cos(Mathf.Deg2Rad * penangle);
            if(relative_thickness<= 0 || pen / relative_thickness >= Random.Range(0, 1f)){
                //print("penned" + relative_thickness +"mm");
                if(!isFake){
                    if(hit.collider.GetComponent<armor>().isTrack && damage<100) damage = (int)(damage/2);
                    if(!PhotonNetwork.IsConnected) hit.transform.GetComponentInParent<hp_script>().offline_dmg_from(tank_shooter);
                    hit.transform.GetComponentInParent<hp_script>().view.RPC("take_damage", RpcTarget.OthersBuffered, (int)damage, shooter);
                    //hit.transform.GetComponentInParent<hp_script>().hp -= (int)damage;
                    hit.transform.GetComponentInParent<hp_script>().take_damage((int)damage, shooter);

                    //GameObject.FindObjectOfType<enable_controls>().view.RPC("PLAY_SOUND", RpcTarget.All, "hit", end_pos.x, end_pos.y, end_pos.z, 15, false);
                    //if(!PhotonNetwork.IsConnected)GameObject.FindObjectOfType<enable_controls>().PLAY_SOUND("hit", end_pos.x, end_pos.y, end_pos.z, 15, false);
                    if(play_hitsound)
                    {//IF THIS IS THE PLAYER HITTING SOMETHING
                        HIT_MARKER.PLAY();
                        AAA.SCORE += damage / 10f;
                        AAA.DAMAGE += (int)damage;
                        AAA.total_damage += (int)damage;
                        if (relative_thickness>0 && hit.transform.GetComponentInParent<hp_script>().hp <= 0)
                        {//IF hit something that's not infantry, and IF the shot killed it, then kills++ (for achievement/objectives)
                            AAA.ach_tanks++;
                        } 
                        else if(relative_thickness==0 && hit.transform.GetComponentInParent<hp_script>().hp <= 0)
                        {//0 MM means hit infantry. And if it killed, then infantrykills++ (for achievements/objectives)
                            AAA.ach_infantry++;
                        }

                    }

                    GameObject new_bullet_hole = Instantiate(Resources.Load<GameObject>("bullet hole"), hit.point, Quaternion.LookRotation(hit.normal, Vector3.up));
                    new_bullet_hole.transform.forward = hit.normal;
                    new_bullet_hole.transform.position = new_bullet_hole.transform.position - transform.forward*0.02f;
                    new_bullet_hole.transform.localScale = Vector3.one * trail_size * 1.4f;
                    new_bullet_hole.transform.parent = hit.collider.transform;
                    hit.transform.GetComponentInParent<hp_script>().view.RPC("spawn_bullet_hole", RpcTarget.Others, hit.collider.name, new_bullet_hole.transform.localPosition, new_bullet_hole.transform.forward, trail_size*1.4f);
                }
            } else{
                //reduce armor depending on bullet damage, if it didnt pen
                hit.collider.GetComponent<armor>().thickness -= damage * 0.05f;
                //print(hit.collider.name+" now at "+hit.collider.GetComponent<armor>().thickness);

                if (!isFake)
                {
                    bool ignore_sound = false;
                    string ricochet_sound = "ricochet";
                    if (damage < 10) { ricochet_sound = "ricochet light"; if (Random.Range(0, 1f) > 0.2f) { ignore_sound = true; } }
                    if (!ignore_sound)
                    {
                        GameObject.FindObjectOfType<enable_controls>().view.RPC("PLAY_SOUND", RpcTarget.All, ricochet_sound, end_pos.x, end_pos.y, end_pos.z, 15, false);
                        if (!PhotonNetwork.IsConnected) GameObject.FindObjectOfType<enable_controls>().PLAY_SOUND(ricochet_sound, end_pos.x, end_pos.y, end_pos.z, 15, false);
                    }

                    if (play_hitsound) HIT_MARKER.BOUNCE_PLAY();
                    if (play_hitsound) AAA.SCORE += damage / 33f;
                }
                
            }
        }else{
            //if(didHit)print(hit.collider.gameObject.name);
            end_pos = transform.position + transform.forward * 1000;
            if(didHit) end_pos = hit.point;
        }


        line.positionCount = 2;
        line.SetPositions(new Vector3[]{start_pos, end_pos});
        line.widthMultiplier = trail_size;
        grayness = Random.Range(0.5f, 1);




        GameObject new_bang = Instantiate(bang, transform.parent);
        new_bang.transform.position = transform.position;
        new_bang.GetComponent<bang_script>().bullet_size = trail_size;
        transform.parent = null;
    }

    // Update is called once per frame
    void Update()
    {
        linealpha -= Time.deltaTime * 0.75f;
        line.startColor = new Color(grayness, grayness, grayness, linealpha);
        line.endColor = new Color(grayness, grayness, grayness, linealpha);
    }
    public void delete_this(){
        if(isFake){
            if(GetComponent<PhotonView>().IsMine)PhotonNetwork.Destroy(gameObject);
            if(!PhotonNetwork.IsConnected) Destroy(gameObject);
        } else{
            Destroy(gameObject);
        }
    }
}
