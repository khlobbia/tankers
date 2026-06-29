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
    public bool nest;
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
    [HideInInspector]public bool killcams=false;
        private Camera[] cams;

    [HideInInspector]public bool refreshed_after_death;

    public string description;
    public int tier;//-1 for special
    public int type;//0 for light tank,     1 for medium tank,     2 for 2-man tank,     3 for TD,     4 for anti-infantry
    public int display_firepower;//damage of one pellet
    public int display_armor; //most armored front plate unangled
    public int display_mobility; //acc * 2, max of 10

    private float ram_cooldown;
    [HideInInspector]public List<hp_script> ram_queue = new List<hp_script>();
    [HideInInspector]public List<int> ram_queue_dmg = new List<int>();


    void Awake()
    {
        if (!hp_counter) hp_counter = GetComponent<hp_script>();
        hp_counter.hp = max_hp;
        crew_actor_nr = new int[max_crew];
        ded_mat = Resources.Load<Material>("ded tank");
        rb = GetComponent<Rigidbody>();
        isDestroyed = false;
        killcams = false;
        cams = GetComponentsInChildren<Camera>(true);
        //gameObject.layer = LayerMask.NameToLayer("TANK");
        for (int i = 0; i < max_crew; i++)
        {
            crew_actor_nr[i] = -1;
        }


        if (!bot && (!PhotonNetwork.IsConnected||view.IsMine) && potions_script.left_dmg > 0)
        {
            GameObject gun = GUNNER_CTRLS;
            if (!GUNNER_CTRLS) gun = DRIVER_CTRLS;
            gun.GetComponentInChildren<gun_script>().damage *= 2;
        }
        if (!bot && (!PhotonNetwork.IsConnected||view.IsMine) && potions_script.left_firerate > 0)
        {
            GameObject gun = GUNNER_CTRLS;
            if (!GUNNER_CTRLS) gun = DRIVER_CTRLS;
            gun.GetComponentInChildren<gun_script>().reload_time /= 2;
        }
        if (!bot && (!PhotonNetwork.IsConnected||view.IsMine) && potions_script.left_acc > 0)
        {
            acc *= 4;
            max_speed *= 1.5f;
        }
        if (!bot && (!PhotonNetwork.IsConnected || view.IsMine) && potions_script.left_hp > 0)
        {
            if (!PhotonNetwork.IsConnected) hp_counter.hp += max_hp;
            hp_counter.view.RPC("take_damage", RpcTarget.AllBuffered, -max_hp, view.ViewID);
        }
    }
    private void Start() {
        // GameObject new_bang = Instantiate(explosion, transform.position, transform.rotation, transform);
        //     new_bang.GetComponent<bang_script>().size = 20;
    }

    // Update is called once per frame
    void Update()
    {
        //if(!bot) print(hp_counter.last_dmg_from);
        rams();
        move_cams();

        if(!isDestroyed && (hp_counter.hp<=0 || (bot&&transform.position.y<=-10))){
            hp_counter.hp=9999;
            isDestroyed = true;

            if(view.IsMine || !PhotonNetwork.IsConnected){
                string uname = AAA.username;
                if(bot) uname = "";
                enable_controls.WRITE_KILLFEED(uname, TANK_NAME);
            }

            Destroy(GetComponentInChildren<tank_driving_script>());
            if(GetComponentInChildren<gun_script>())GetComponentInChildren<gun_script>().unscope();
            Destroy(GetComponentInChildren<gun_script>());
            Destroy(GetComponentInChildren<bot_gunner>());

            MeshRenderer[] all_meshes=GetComponentsInChildren<MeshRenderer>();
            for(int i = 0; i < all_meshes.Length; i++){all_meshes[i].material = ded_mat;}

            GameObject.FindObjectOfType<enable_controls>().PLAY_SOUND("explode", transform.position.x, transform.position.y, transform.position.z, 250, false);

            GameObject new_bang = Instantiate(explosion, transform.position, transform.rotation);
            new_bang.GetComponent<bang_script>().size = 20;
            
            Invoke("start_move_cams", 2);
             Invoke("delete_me", 5);
        }


        
    }
    [PunRPC]public void update_crew(int position, int actornr){
        crew_actor_nr[position] = actornr;
    }
    public void rams()
    {
        ram_cooldown -= Time.deltaTime;
        if(ram_cooldown <= 0)
        {
            ram_cooldown = 0.5f;
            clear_ram_queue();
        }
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
    
    private void OnCollisionEnter(Collision other) {
        //if(ram_cooldown > 0)return;
        if(hp_counter.hp <= 0 || hp_counter.hp > 9000 || isDestroyed) return;
        if(PhotonNetwork.IsConnected && !view.IsMine) return;

        tank_stats other_tank = other.collider.GetComponentInParent<tank_stats>();
        if(!other_tank) return;
        if(other_tank.isDestroyed || other_tank.hp_counter.hp<=0 || other_tank.hp_counter.hp > 9000)return;

        Rigidbody otherRB = other_tank.rb;
        float damage = 0.1f * rb.mass * Mathf.Pow(Vector3.Magnitude(otherRB.velocity - rb.velocity), 2);
        damage /= 10000;

        if(PhotonNetwork.IsConnected)
        {
            ram_queue.Add(other_tank.hp_counter);
            ram_queue_dmg.Add((int)damage);
        }
        other_tank.hp_counter.take_damage((int)damage, view.ViewID);
        if(other_tank.hp_counter.hp <=0) AAA.ach_tanks++;

        if(!bot && !enemy)
        {
            AAA.SCORE+= damage / 5;
            AAA.DAMAGE += (int)damage;
            AAA.total_damage += (int)damage;
        }
    }

    //when ramming, the collision is checked on EVERY FRAME of collision, so trying to call RPCs to deal ram damage continuously causes too much lag. Thus, every ram hit is added to a queue, and every 0.5secs, all the rams in said queue are RPCed together.
    public void clear_ram_queue()
    {
        while(ram_queue.Count > 0)
        {
            //take a tank in the queue, add up all its existing ram entries' damage, and send it through a single RPC
            //repeat until all tanks have been covered
            hp_script looking_victim = ram_queue[0];
            int tot_dmg = 0;

            for(int i = 0; i < ram_queue.Count; i++)
            {
                if(looking_victim == ram_queue[i]) 
                {
                    tot_dmg += ram_queue_dmg[i];

                    ram_queue.RemoveAt(i);
                    ram_queue_dmg.RemoveAt(i);
                    i--;
                }
            }

            looking_victim.view.RPC("take_damage", RpcTarget.OthersBuffered, tot_dmg, view.ViewID);
        }
    }



    public void start_move_cams()
    {
        if(bot) return;
        killcams = true;

        GameObject.FindObjectOfType<enable_controls>().PLAY_SOUND("killcam swoop", transform.position.x, transform.position.y, transform.position.z, 10, false);
    }
    public void move_cams()
    {
        if(!killcams) return;
        if(PhotonNetwork.IsConnected && (hp_counter.last_dmg_from == -1 || !PhotonView.Find(hp_counter.last_dmg_from))) return;

        Transform target = null;
        if (PhotonNetwork.IsConnected)
        {
            target = PhotonView.Find(hp_counter.last_dmg_from).transform;
        }
        else
        {
            target = hp_counter.tank_last_dmg_from.transform;
        }

        for(int i = 0; i < cams.Length; i++)
        {
            Transform looking = cams[i].transform;
            looking.position = Vector3.Lerp(looking.position, target.position + (looking.position - target.position).normalized * 5, Time.deltaTime * 3);
            looking.forward = Vector3.Lerp(looking.forward, (target.position - looking.position).normalized, Time.deltaTime*3);
        }
    }

}
