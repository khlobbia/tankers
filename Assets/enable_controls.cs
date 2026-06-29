using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using ExitGames.Client.Photon.StructWrapping;
using Photon.Realtime;
using UnityEngine.UI;

public class enable_controls : MonoBehaviourPunCallbacks
{
    public static tank_stats[] ALL_TANKS;
    public static List<tank_stats> RED_TANKS;
    public static List<tank_stats> FRIENDLY_TANKS;
    public static List<tank_stats> RED_NESTS;
    public static person_script[] ALL_PEOPLE;

    public GameObject main_tank;//tank to control
    [HideInInspector]public tank_stats stats;
    public bool inTank;


    public GameObject spectator;
    public Animation black_fade_anim;
    [HideInInspector]public GameObject DRIVER_CTRLS;
    [HideInInspector]public GameObject GUNNER_CTRLS;


    [HideInInspector]public GameObject empty_tank_to_delete;


    [HideInInspector]public GameObject[] all_buttons;
    [HideInInspector] public List<GameObject> all_spawners;
    public bool showing_spawners;
    public GameObject list_button_template;
    public GameObject spawner_template;
    public GameObject SELECTION_BUTTONS;
    public GameObject join_text;
    public float next_refresh_in;

    public GameObject SOUND_OBJ;
    [HideInInspector] public PhotonView view;

    public Button[] control_buttons;
    public GameObject key1;
    public float timer;
    ColorBlock default_block;

    public static Text killfeed_text;
    public Text killfeed_local;
    public static PhotonView static_view;
    [HideInInspector]public float hide_killfeed_timer;

    public string[] tank_names;

    public int spawn=0;
    public chat_script chatter;



    private void Awake()
    {
        REFRESH_TANKLIST();
        
        if (PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.Name == "sandbox")
        {
            PhotonNetwork.CurrentRoom.IsOpen = true;
            for (int i = 0; i < RED_TANKS.Count; i++)
            {
                Destroy(RED_TANKS[i].gameObject);
            }
            for (int i = 0; i < ALL_PEOPLE.Length; i++)
            {
                Destroy(ALL_PEOPLE[i].gameObject);
            }
        }
    }
    public static void REFRESH_TANKLIST()
    {
        ALL_TANKS = FindObjectsOfType<tank_stats>();

        RED_TANKS = new List<tank_stats>();
        FRIENDLY_TANKS = new List<tank_stats>();
        RED_NESTS = new List<tank_stats>();
        for (int i = 0; i < ALL_TANKS.Length; i++)
        {
            if (ALL_TANKS[i].enemy)
            {
                if (ALL_TANKS[i].nest)
                {
                    RED_NESTS.Add(ALL_TANKS[i]);
                }
                else
                {
                    RED_TANKS.Add(ALL_TANKS[i]);
                }

            }
            else
            {
                FRIENDLY_TANKS.Add(ALL_TANKS[i]);
            }
        }

        ALL_PEOPLE = FindObjectsOfType<person_script>();
}


    void Start()
    {
        SELECTION_BUTTONS.SetActive(true);
        black_fade_anim.enabled = false;
        spectator.SetActive(true);
        //stats = main_tank.GetComponentInChildren<tank_stats>();
        inTank = false;
        view = GetComponent<PhotonView>();
        killfeed_text = killfeed_local;
        static_view = view;
        default_block = control_buttons[0].colors;
        default_block.normalColor = Color.white;
        showing_spawners = false;
        update_tank_list();

        /*DRIVER_CTRLS = stats.DRIVER_CTRLS;
        DRIVER_CTRLS.SetActive(false);
        GUNNER_CTRLS = stats.GUNNER_CTRLS;
        GUNNER_CTRLS.SetActive(false);
        stats.view.OwnerActorNr = -1;*/

        Cursor.lockState = CursorLockMode.None;
    }


    [PunRPC]public void PLAY_SOUND(string sound_name, float x, float y, float z, int min_distance, bool isMusic){
        GameObject new_sound = Instantiate(SOUND_OBJ, new Vector3(x, y, z), Quaternion.Euler(0, 0, 0));
        
        sound_obj_script new_sound_properties = new_sound.GetComponent<sound_obj_script>();
        new_sound_properties.sound = Resources.Load<AudioClip>("SFX/"+sound_name);
        new_sound_properties.min_distance = min_distance;
        new_sound_properties.isMusic = isMusic;
        if(sound_name == "ricochet") new_sound_properties.GetComponent<AudioSource>().pitch = Random.Range(0.5f, 2);
        if(sound_name == "ricochet light") new_sound_properties.GetComponent<AudioSource>().pitch = Random.Range(0.5f, 2f);
    }

    public void set_new_tank(tank_stats new_stats){
        exit_controls();
        stats = new_stats;
        main_tank = stats.gameObject;

        DRIVER_CTRLS = stats.DRIVER_CTRLS;
        if(DRIVER_CTRLS)DRIVER_CTRLS.SetActive(false);
        GUNNER_CTRLS = stats.GUNNER_CTRLS;
        if(GUNNER_CTRLS)GUNNER_CTRLS?.SetActive(false);

        spectator.GetComponent<spectator_cam_script>().spectating_tank = main_tank;
    }

    public void exit_controls()
    {
        //foreach(Button control_button in control_buttons) control_button.gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        spectator.GetComponent<spectator_cam_script>().spectating_tank = null;
        spectator.SetActive(true);
        inTank = false;
        SELECTION_BUTTONS.SetActive(true);
        key1.SetActive(true);
        update_tank_list();

        if(DRIVER_CTRLS){
        if(stats.crew_actor_nr[0]==PhotonNetwork.LocalPlayer.ActorNumber) stats.view.RPC("update_driver_username", RpcTarget.AllBuffered, "");
        DRIVER_CTRLS.SetActive(false);
        if(stats.crew_actor_nr[0]==PhotonNetwork.LocalPlayer.ActorNumber) stats.view.RPC("update_crew",RpcTarget.AllBuffered, 0, -1);}

        if(GUNNER_CTRLS && stats.max_crew>=2){
        GUNNER_CTRLS.SetActive(false);
        if(stats.crew_actor_nr[1]==PhotonNetwork.LocalPlayer.ActorNumber) stats.view.RPC("update_crew",RpcTarget.AllBuffered, 1, -1);}
    }





    void Update()
    {
        next_refresh_in -= Time.deltaTime;
        if (next_refresh_in <= 0)
        {
            next_refresh_in = 10;
            update_tank_list();
        }


        //if (PhotonNetwork.IsConnected) join_text.GetComponent<Text>().text = PhotonNetwork.CloudRegion + " - room: " + PhotonNetwork.CurrentRoom.Name;
        if (AAA.GAMEOVER)
        {
            spectator.SetActive(true);
        }

        if (Camera.main) Camera.main.useOcclusionCulling = false;
        hide_killfeed_timer -= Time.deltaTime;
        if (hide_killfeed_timer <= 0) killfeed_local.text = "";

        if (inTank && !main_tank) exit_controls();

        try_join_seat();

        anim_control_buttons();

        if (stats && stats.hp_counter.hp < 9000)
        {
            control_buttons[0].gameObject.SetActive(true);
            control_buttons[1].gameObject.SetActive(true);

            if (stats.crew_actor_nr[0] == -1) { control_buttons[1].interactable = true; } else { control_buttons[1].interactable = false; }

            if (stats.max_crew >= 2)
            {
                control_buttons[2].gameObject.SetActive(true);
                if (stats.crew_actor_nr[1] == -1) { control_buttons[2].interactable = true; } else { control_buttons[2].interactable = false; }
            }
            else
            {
                control_buttons[2].gameObject.SetActive(false);
            }
        }
        else
        {
            foreach (Button control_button in control_buttons) control_button.gameObject.SetActive(false);
        }

        
    }
    public void try_join_seat()
    {
        if(settings_script.settings_active || chatter.chatting) return;

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            try_join_seat(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            try_join_seat(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && stats.max_crew >= 2)
        {
            try_join_seat(2);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            try_join_seat(3);
        }
    }
    public void try_join_seat(int which)//when pressing button
    {
        if(settings_script.settings_active) return;

        if (which==0)
        {
            exit_controls();
            update_tank_list();
        }
        if (which==1)
        {
            if (stats.crew_actor_nr[0] != -1)
            {
                GetComponent<chat_script>().write_to_chat("[System] This seat is taken!");
            }

            if (stats.crew_actor_nr[0] != -1 || stats.hp_counter.hp > 9000) return;

            take_control(stats, DRIVER_CTRLS, 0);
            stats.view.RPC("update_driver_username", RpcTarget.AllBuffered, AAA.username);
        }
        if (which==2 && stats.max_crew >= 2)
        {
            if (stats.crew_actor_nr[1] != -1)
            {
                GetComponent<chat_script>().write_to_chat("[System] This seat is taken!");
            }

            if (stats.crew_actor_nr[1] != -1 || stats.hp_counter.hp > 9000) return;

            take_control(stats, GUNNER_CTRLS, 1);
        }
        if(which == 3 && AAA.planes > 0)
        {
            AAA.planes--;
            AAA.write_data();
            int planetype = Random.Range(0, 3);
            string planename = "plane";
            switch (planetype)
            {
                case 1:
                    planename = "bomber";
                    break;
                case 2:
                    planename = "attacker";
                    break;
            }

            GameObject newplane;
            if (PhotonNetwork.IsConnected)
            {
                newplane = PhotonNetwork.Instantiate("PLANES/"+planename, new Vector3(0, Random.Range(100,150), -300), Quaternion.Euler(0, 0, 0));
            }
            else
            {
                newplane = Instantiate(Resources.Load<GameObject>("PLANES/"+planename), new Vector3(0, 125, -300), Quaternion.Euler(0, 0, 0));
            }
            tank_stats planestats = newplane.GetComponent<tank_stats>();
            set_new_tank(planestats);
            take_control(stats, DRIVER_CTRLS, 0);
        }
    }

    public void take_control(tank_stats current_stats, GameObject controls_to_enable, int seatnr){
        if (AAA.GAMEOVER) return;
        exit_controls();

        controls_to_enable.SetActive(true);
        current_stats.view.RPC("update_crew", RpcTarget.AllBuffered, seatnr, PhotonNetwork.LocalPlayer.ActorNumber);
        //current_stats.view.RequestOwnership();
        spectator.SetActive(false);
        inTank = true;
        SELECTION_BUTTONS.SetActive(false);
        key1.SetActive(false);
        delete_all_buttons();
        delete_all_spawners();
        play_anim();
    }

            public void play_anim(){
                black_fade_anim.Stop();
                black_fade_anim.enabled =true;
                black_fade_anim.Play();
            }


    
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {


        //when someone else leaves makes sure to update ALL tanks, so that the seat is now marked as empty. 
        //and if there are any empty tanks then delet them.
        


        if(PhotonNetwork.IsMasterClient){
            REFRESH_TANKLIST();
            for(int looking = 0; looking < ALL_TANKS.Length; looking++)
            {
                tank_stats looking_stats = ALL_TANKS[looking];
                int empty_seats=0;

                for(int i = 0; i < looking_stats.crew_actor_nr.Length;i++){
                    if(looking_stats.crew_actor_nr[i]==otherPlayer.ActorNumber) looking_stats.view.RPC("update_crew", RpcTarget.AllBuffered, i, -1);
                    if(looking_stats.crew_actor_nr[i]==-1) empty_seats++;
                }
                if(empty_seats == looking_stats.crew_actor_nr.Length) {
                    empty_tank_to_delete = looking_stats.gameObject;
                    looking_stats.view.RequestOwnership();
                    Invoke("delete_empty_tank", 1);
                }
            }
        }
        
    }
            public void delete_empty_tank(){
                PhotonNetwork.Destroy(empty_tank_to_delete);
                if(!empty_tank_to_delete.GetComponent<PhotonView>().IsMine) Destroy(empty_tank_to_delete);
                REFRESH_TANKLIST();
            }


    public void update_tank_list(){
        if (AAA.GAMEOVER)
        {
            spectator.GetComponent<spectator_cam_script>().spectating_tank = null;
            spectator.SetActive(true);
            return;
        }


        REFRESH_TANKLIST();
        if(!inTank)
        {
            next_refresh_in = 0;
            delete_all_buttons();
            join_text.SetActive(false);

            all_buttons = new GameObject[ALL_TANKS.Length];

            int ypos_button=-200+50;
            for(int i = 0; i < ALL_TANKS.Length; i++){
                //creating all da new buttons
                if(ALL_TANKS[i].bot){

                } else{
                    join_text.SetActive(true);
                    GameObject new_button = Instantiate(list_button_template, GetComponentInChildren<Canvas>().transform);
                    new_button.GetComponent<RectTransform>().anchoredPosition = new Vector3(-50, ypos_button);
                    new_button.GetComponent<tank_select_button>().assigned_tank = ALL_TANKS[i];
                    new_button.GetComponent<tank_select_button>().controls = this;
                    new_button.GetComponent<tank_select_button>().isSpawner = false;
                    new_button.GetComponentInChildren<Text>().text = ALL_TANKS[i].TANK_NAME;

                    /*new_button.GetComponentInChildren<Text>().text += " (";
                    int people_already_in_tank = 0;
                    if (ALL_TANKS[i].crew_actor_nr[0] != -1) people_already_in_tank++;
                    if (ALL_TANKS[i].max_crew >= 2 && ALL_TANKS[i].crew_actor_nr[1] != -1) people_already_in_tank++;
                    new_button.GetComponentInChildren<Text>().text += ""+people_already_in_tank+ "/"+ALL_TANKS[i].max_crew+")";*/
                    new_button.GetComponent<tank_select_button>().seat_imgs[0].enabled = ALL_TANKS[i].max_crew >= 2;
                    new_button.GetComponent<tank_select_button>().seat_imgs[1].enabled = ALL_TANKS[i].crew_actor_nr[0] != -1;
                    new_button.GetComponent<tank_select_button>().seat_imgs[2].enabled = ALL_TANKS[i].max_crew >= 2 && ALL_TANKS[i].crew_actor_nr[1] != -1;


                    all_buttons[i] = new_button;
                    ypos_button -= 50;
                }
            }
        }

        if (inTank)
        {
            next_refresh_in = 10;
        }
        else
        {
            next_refresh_in = 1;
        }
        
    }
    public void delete_all_buttons(){
        for(int i = 0; i < all_buttons.Length;i++) Destroy(all_buttons[i]);//deleting all existing buttons
    }




    public void show_spawners()
    {
        showing_spawners = !showing_spawners;
        delete_all_spawners();
        if (showing_spawners)
        {
            int ypos_button=-150;
            for (int i = AAA.owned_tanks.Count-1; i >=0; i--)
            {
                GameObject new_button = Instantiate(spawner_template, GetComponentInChildren<Canvas>().transform);
                new_button.GetComponent<RectTransform>().anchoredPosition = new Vector3(360, ypos_button);
                new_button.GetComponent<tank_select_button>().assigned_tank_name = AAA.owned_tanks[i];
                new_button.GetComponent<tank_select_button>().controls = this;
                new_button.GetComponent<tank_select_button>().isSpawner = true;
                new_button.GetComponentInChildren<Text>().text = AAA.owned_tanks[i];

                all_spawners.Add(new_button);

                ypos_button -= 50;
            }
        }
    }
    public void delete_all_spawners()
    {
        if (all_spawners == null) return;
        for (int i = 0; i < all_spawners.Count; i++) Destroy(all_spawners[i]);
        all_spawners = new List<GameObject>();
    }
    public void spawn_new_tank(string tank_name)
    {
        show_spawners();
        //int point = pick_point();
        Vector3 spawpos = Vector3.zero;

        switch (spawn)
        {
            case 0://default
                spawpos = new Vector3(Random.Range(15, 45), 10, -12);
                break;
            case 1: //hill houses
                spawpos = new Vector3(-200, 25, 280);
                spawpos += new Vector3(Random.Range(-35f, 35f), 0, Random.Range(-35f, 35f));
                break;
            case 2: //mountain
                spawpos = new Vector3(330, 60, 390);
                spawpos += new Vector3(Random.Range(-35f, 35f), 0, Random.Range(-35f, 35f));
                break;
            case 3://sniper fort
                spawpos = new Vector3(20, 5, -100);
                spawpos += new Vector3(Random.Range(0, 10f), 0, Random.Range(-0, 0));
                break;
        }
        

        if (PhotonNetwork.IsConnected)
        {
            GameObject newtank = PhotonNetwork.Instantiate("TANKS/" + tank_name, spawpos, Quaternion.Euler(0, 0, 0));
            set_new_tank(newtank.GetComponent<tank_stats>());
        }
        else
        {
            GameObject newtank = Instantiate(Resources.Load<GameObject>("TANKS/" + tank_name), spawpos, Quaternion.Euler(0, 0, 0));
            set_new_tank(newtank.GetComponent<tank_stats>());
        }

    }
    public int pick_point()
    {
        //pick random spawn. Can only spawn at default base for first 3 minutes of game (if not playing sandbox). 
        int point = Random.Range(0, 4);
        if(timeR.STATIC_TIME > 600-180)
        {
            point = 0;
        }
        if(PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.Name == "sandbox")
        {
            point = Random.Range(0, 4);
        }
        return point;
    }
    public void pick_new_spawnpoint(int newpt)
    {
        spawn = newpt;
    }
    public void spawn_random()
    {
        Vector3 spawpos = new Vector3(Random.Range(-100, 100), 10, 0);
        string to_name = tank_names[Random.Range(0, tank_names.Length)];

        if (PhotonNetwork.IsConnected)
        {
            GameObject newtank = PhotonNetwork.Instantiate("TANKS/" + to_name, spawpos, Quaternion.Euler(0, 0, 0));
            set_new_tank(newtank.GetComponent<tank_stats>());
        }
        else
        {
            GameObject newtank = Instantiate(Resources.Load<GameObject>("TANKS/" + to_name), spawpos, Quaternion.Euler(0, 0, 0));
            set_new_tank(newtank.GetComponent<tank_stats>());
        }
    }

    public static void WRITE_KILLFEED(string uname, string killed_tank)
    {
        /*static_view.RPC("write_local_killfeed", RpcTarget.All, uname, killed_tank);
        if (!PhotonNetwork.IsConnected) static_view.transform.GetComponent<enable_controls>().write_local_killfeed(uname, killed_tank);*/

        GameObject.FindObjectOfType<enable_controls>().view.RPC("write_local_killfeed", RpcTarget.All, uname, killed_tank);
        if (!PhotonNetwork.IsConnected) GameObject.FindObjectOfType<enable_controls>().write_local_killfeed(uname, killed_tank);
    }
    [PunRPC]
    public void write_local_killfeed(string uname, string killed_tank){
        if (uname == null) uname = "";
        if(uname.Length>0) uname+="'s";
        killfeed_text.text+= uname +" "+ killed_tank + " destroyed\n";
        hide_killfeed_timer = 5;
    }


    public void anim_control_buttons(){
        timer += Time.deltaTime;
        for(int i = 1; i < 3; i++){
            Button looking = control_buttons[i];
            if (looking.interactable && !inTank)
            {
                float col_mult = Mathf.Sin(timer * 5) * 0.25f + 0.75f;

                ColorBlock block = looking.colors;
                block.normalColor = new Color(col_mult, col_mult, col_mult, 1);
                looking.colors = block;

                float size = Mathf.Sin(timer * 5) * 0.05f + 0.375f;
                looking.transform.localScale = Vector3.one * size;
            }
            else
            {
                looking.colors = default_block;
                looking.transform.localScale = Vector3.one * 0.375f;
            }
        }
    }
}
