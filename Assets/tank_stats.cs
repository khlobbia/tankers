using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using System;

public class tank_stats : MonoBehaviourPunCallbacks
{
    public string TANK_NAME;//CASE SENSITIVE! MATCH WITH GAME OBJECT NAME AND ICON NAME!
    public string DRIVER_USERNAME;
    public bool bot;
    public bool enemy;
    public PhotonView view;
    [HideInInspector]public int maxhp;
    public int max_hp;
    public hp_script hp_counter;
    public float max_speed;
    public float acc;
    public float traverse_speed;
    public int max_crew;
    public int custom_cam_distance; //how far 3rd person camera should be
    public float custom_cam_height;
    public bool ignore_camera_obstruction;//ignore raycasts for camera, buildings will clip through 3rd person camera

    public GameObject DRIVER_CTRLS;
    public GameObject GUNNER_CTRLS;
    public int[] crew_actor_nr;
    [HideInInspector] public Material ded_mat;
    public GameObject explosion;

    [HideInInspector]public Rigidbody rb;//used by bot gunners to target the center of mass

    [HideInInspector]public bool isDestroyed;

    [HideInInspector]public bool refreshed_after_death;

    public string description;
    public int tier;//-1 for special
    public int type;//0 for light tank,     1 for medium tank,     2 for 2-man tank,     3 for TD,     4 for anti-infantry


    void Awake()
    {
        if(!hp_counter) hp_counter= GetComponent<hp_script>();
        hp_counter.hp = max_hp;
        crew_actor_nr = new int[max_crew];
        ded_mat = Resources.Load<Material>("ded tank");
        rb = GetComponent<Rigidbody>();
        isDestroyed = false;
        //gameObject.layer = LayerMask.NameToLayer("TANK");
        for(int i = 0; i < max_crew; i++){
            crew_actor_nr[i] = -1;
        }
    }
    private void Start() {
        // GameObject new_bang = Instantiate(explosion, transform.position, transform.rotation, transform);
        //     new_bang.GetComponent<bang_script>().size = 20;
    }

    // Update is called once per frame
    void Update()
    {
        if(!isDestroyed && (hp_counter.hp<=0 || (bot&&transform.position.y<=-10))){
            hp_counter.hp=9999;
            isDestroyed = true;

            if(view.IsMine || !PhotonNetwork.IsConnected){
                string uname = AAA.username;
                if(bot) uname = "";
                enable_controls.WRITE_KILLFEED(uname, TANK_NAME);
            }

            Destroy(GetComponentInChildren<tank_driving_script>());
            Destroy(GetComponentInChildren<gun_script>());
            Destroy(GetComponentInChildren<bot_gunner>());

            MeshRenderer[] all_meshes=GetComponentsInChildren<MeshRenderer>();
            for(int i = 0; i < all_meshes.Length; i++){all_meshes[i].material = ded_mat;}

            GameObject.FindObjectOfType<enable_controls>().PLAY_SOUND("explode", transform.position.x, transform.position.y, transform.position.z, 250, false);

            GameObject new_bang = Instantiate(explosion, transform.position, transform.rotation);
            new_bang.GetComponent<bang_script>().size = 20;
            
             Invoke("delete_me", 5);
        }


        
    }
    [PunRPC]public void update_crew(int position, int actornr){
        crew_actor_nr[position] = actornr;
    }


    public void delete_me(){

        //if(!view.IsMine){view.RequestOwnership(); Invoke("delete_me", 0.1f);}

        if(view.IsMine)PhotonNetwork.Destroy(view);
        if(!PhotonNetwork.IsConnected) Destroy(gameObject);
    }
    private void OnDestroy() {
        if(refreshed_after_death)return;
        enable_controls.REFRESH_TANKLIST();
        refreshed_after_death = true;
    }


    [PunRPC]public void update_driver_username(string newname){
        DRIVER_USERNAME = newname;
    }

}
