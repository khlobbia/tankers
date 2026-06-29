using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class enemy_spawner : MonoBehaviour
{
    public timeR le_timer;
    public GameObject nest_spawns;
    [HideInInspector]public Vector3[] nsp_pos;
    void Start()
    {
        if (PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.Name == "sandbox")
        {
            Destroy(gameObject);
            return;
        }

        if (!le_timer) le_timer = FindAnyObjectByType<timeR>();
        InvokeRepeating("spawn_new_tanks", 3, 10);
        InvokeRepeating("spawn_new_people", 1, 60);
        InvokeRepeating("spawn_new_nests", 4, 25);

        Invoke("start_spawns", 0.1f);
        
        /*
        Vector3 spawnpos = new Vector3(Random.Range(-15, 15), 10, 65);
        GameObject newtank = PhotonNetwork.Instantiate("TANKS/Mk.L Enemy", spawnpos, Quaternion.Euler(0, 0, 0));
        PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                    for(int v = 0; v < views.Length; v++) {
                        views[v].RequestOwnership();
                        views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                    }
        */
    }

    public void start_spawns()
    {
        get_nest_spawns();
        starting_tanks();
    }
    public void starting_tanks()
    {
        bool onlin = PhotonNetwork.IsConnected;
        if (PhotonNetwork.IsMasterClient && PhotonNetwork.IsConnected)
        {
            GameObject newtank = PhotonNetwork.Instantiate("TANKS/Mk.L Friendly", new Vector3(20, 2, 20), Quaternion.Euler(0, 150, 0));
            PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
            for (int v = 0; v < views.Length; v++)
            {
                views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                views[v].RequestOwnership();
            }

            GameObject newtank2 = PhotonNetwork.Instantiate("TANKS/Mk.L Enemy", new Vector3(-7, 4, 50), Quaternion.Euler(0, 0, 0));
            PhotonView[] views2 = newtank2.GetComponentsInChildren<PhotonView>();
            for (int v = 0; v < views2.Length; v++)
            {
                views2[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                views2[v].RequestOwnership();
            }

            GameObject newmgnest = PhotonNetwork.Instantiate("TANKS/mgnest", new Vector3(45, 3+2, 345), Quaternion.Euler(0, 0, 0));
            newmgnest.transform.forward = cart_script.CARTPOS - newmgnest.transform.position;
            PhotonView[] mgviews = newmgnest.GetComponentsInChildren<PhotonView>();
            for (int v = 0; v < mgviews.Length; v++)
            {
                mgviews[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                mgviews[v].RequestOwnership();
            }

            Vector3 person_spawn = new Vector3(-2,2,25);
            for(int i = 0; i < 4; i ++)
            {
                GameObject newperson = PhotonNetwork.Instantiate("TANKS/person friendly", person_spawn, Quaternion.Euler(0, 0, 0));
                PhotonView[] personviews = newperson.GetComponentsInChildren<PhotonView>();
                for (int v = 0; v < personviews.Length; v++)
                {
                    personviews[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                    personviews[v].RequestOwnership();
                }

                person_spawn += new Vector3(Random.Range(-2, 2f), 0, Random.Range(-2, 2f));
            }
        }

        if (!onlin)
        {
            Vector3 person_spawn = new Vector3(-2,2,25);
            for(int i = 0; i < 4; i ++)
            {
                GameObject newperson = Instantiate(Resources.Load<GameObject>("TANKS/person friendly"), person_spawn, Quaternion.Euler(0, 0, 0));
                person_spawn += new Vector3(Random.Range(-2, 2f), 0, Random.Range(-2, 2f));
            }
        }
    }
    //Vector3(-2,2,25)
    public void get_nest_spawns()
    {
        nsp_pos = new Vector3[nest_spawns.transform.childCount];
        for(int i = 0; i < nsp_pos.Length; i++)
        {
            nsp_pos[i] = nest_spawns.transform.GetChild(i).position;
        }
    }
    //Vector3(30,3,350)

    // Update is called once per frame
    void Update()
    {
        if (AAA.GAMEOVER) Destroy(gameObject);
    }

    public void spawn_new_tanks()
    {
        int playercount = 1;
        if (PhotonNetwork.IsConnected) playercount = PhotonNetwork.CurrentRoom.PlayerCount;
        if (enable_controls.RED_TANKS.Count <= 3 + (playercount-1)*2)
        {
            int spawn_amt = Random.Range(1, 4);
            for (int i = 0; i < spawn_amt; i++)
            {
                //choosing what type of light tank to spawn
                int spawn_type = Random.Range(-2, 4);
                string spawn_name = "Mk.L Enemy";
                if (spawn_type == 2 && le_timer.time < le_timer.max_time/1.2f) spawn_name = "Sidewinder Enemy";
                if (spawn_type == 3 && le_timer.time< le_timer.max_time/1.5f) spawn_name = "Boat Machine Enemy";


                Vector3 spawnpos = new Vector3(Random.Range(-200, 200), 10, Random.Range(400, 700));
                if (PhotonNetwork.IsConnected)
                {
                    //GameObject newtank = PhotonNetwork.Instantiate("TANKS/Mk.L Enemy", spawnpos, Quaternion.Euler(0, 0, 0));
                    GameObject newtank = PhotonNetwork.Instantiate("TANKS/"+spawn_name, spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views.Length; v++)
                    {
                        views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        views[v].RequestOwnership();
                    }
                }
                else
                {
                    GameObject newtank = Instantiate(Resources.Load<GameObject>("TANKS/"+spawn_name), spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views.Length; v++)
                    {
                        views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        //views[v].RequestOwnership();
                    }
                }
            }
        }

        if (enable_controls.RED_TANKS.Count <= 5 + (playercount-1)*1.5f && le_timer.time<le_timer.max_time/2.5f)
        {
            int spawn_amt = Random.Range(-3, 2);
            for (int i = 0; i < spawn_amt; i++)
            {
                Vector3 spawnpos = new Vector3(Random.Range(-200, 200), 10, Random.Range(400, 700));
                if (PhotonNetwork.IsConnected)
                {
                    GameObject newtank = PhotonNetwork.Instantiate("TANKS/Mk.I Enemy", spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views.Length; v++)
                    {
                        views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        views[v].RequestOwnership();
                    }
                }
                else
                {
                    GameObject newtank = Instantiate(Resources.Load<GameObject>("TANKS/Mk.I Enemy"), spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views.Length; v++)
                    {
                        views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        //views[v].RequestOwnership();
                    }
                }
            }
        }

        enable_controls.REFRESH_TANKLIST();
    }

    public void spawn_new_people()
    {
        int playercount = 1;
        if (PhotonNetwork.IsConnected) playercount = PhotonNetwork.CurrentRoom.PlayerCount;
        if (enable_controls.ALL_PEOPLE.Length <= 40 + (playercount-1) * 16)
        {
            int spawn_amt = Random.Range(1, 8);
            Vector3 spawnpos = new Vector3(Random.Range(-200, 200), 10, Random.Range(300, 600));
            Vector3 friendly_spawnpos = new Vector3(Random.Range(-50, 50),2,Random.Range(0, 300));
            for (int i = 0; i < spawn_amt; i++)
            {
                if (PhotonNetwork.IsConnected)
                {
                    GameObject newtank = PhotonNetwork.Instantiate("TANKS/person", spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views.Length; v++)
                    {
                        views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        views[v].RequestOwnership();
                    }

                    GameObject newtank2 = PhotonNetwork.Instantiate("TANKS/person friendly", friendly_spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views2 = newtank2.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views2.Length; v++)
                    {
                        views2[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        views2[v].RequestOwnership();
                    }
                }
                else
                {
                    GameObject newtank = Instantiate(Resources.Load<GameObject>("TANKS/person"), spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views.Length; v++)
                    {
                        views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        //views[v].RequestOwnership();
                    }

                    GameObject newtank2 = Instantiate(Resources.Load<GameObject>("TANKS/person friendly"), friendly_spawnpos, Quaternion.Euler(0, 0, 0));
                    PhotonView[] views2 = newtank2.GetComponentsInChildren<PhotonView>();
                    for (int v = 0; v < views2.Length; v++)
                    {
                        views2[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                        //views[v].RequestOwnership();
                    }
                }
            }
        }
        
        enable_controls.REFRESH_TANKLIST();
    }
    
    public void spawn_new_nests()
    {
        List<Vector3> spawns_so_far = new List<Vector3>();
        int playercount = 1;
        if (PhotonNetwork.IsConnected) playercount = PhotonNetwork.CurrentRoom.PlayerCount;
        if (enable_controls.RED_NESTS.Count <= 15 + (playercount-1) * 5)
        {
            int spawn_amt = Random.Range(1, 4);
            for (int i = 0; i < spawn_amt; i++)
            {
                Vector3 spawnpos = nsp_pos[Random.Range(0, nsp_pos.Length)];
                spawnpos += new Vector3(Random.Range(-25,25f), 2.5f, Random.Range(-25, 25f));

                int mates = Random.Range(1, 5);
                for(int j = 0; j < mates; j++)
                {
                    int spawn_type = Random.Range(0, 10);
                    string spawn_name = "mgnest";
                    if(spawn_type >= 6) spawn_name = "atgun";
                    if(spawn_type >= 8 && j == 0) {spawn_name = "bunker"; spawnpos.y += 3; i+= 10; j+=10;}

                    if (PhotonNetwork.IsConnected)
                    {
                        GameObject newtank = PhotonNetwork.Instantiate("TANKS/" + spawn_name, spawnpos, Quaternion.Euler(0, 0, 0));
                        PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                        for (int v = 0; v < views.Length; v++)
                        {
                            views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                            views[v].RequestOwnership();
                        }
                        newtank.transform.forward = cart_script.CARTPOS - spawnpos;
                    }
                    else
                    {
                        GameObject newtank = Instantiate(Resources.Load<GameObject>("TANKS/" + spawn_name), spawnpos, Quaternion.Euler(0, 0, 0));
                        newtank.transform.forward = cart_script.CARTPOS - spawnpos;
                        PhotonView[] views = newtank.GetComponentsInChildren<PhotonView>();
                        for (int v = 0; v < views.Length; v++)
                        {
                            views[v].OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
                            //views[v].RequestOwnership();
                        }
                    }

                    spawnpos += new Vector3(Random.Range(-7.5f, 7.5f), 0, Random.Range(-7.5f, 7.5f));

                    //sometimes the nests spawn too close to eachother, and end up stacking on each other. To prevent this, make a list to keep track of where the nests have spawned so far, and keep shifting the next spawn location until it no longer coincides with an existing nest
                    bool cleared = false;
                    while (!cleared)
                    {
                        cleared = true;
                        for(int looking = 0; looking < spawns_so_far.Count; looking++)
                        {
                            if(Vector3.Distance(spawns_so_far[looking], spawnpos) < 6) cleared = false;
                        }
                        if(!cleared) spawnpos += new Vector3(Random.Range(-7.5f, 7.5f), 0, Random.Range(-7.5f, 7.5f));
                    }
                }
            }
        }
        
        enable_controls.REFRESH_TANKLIST();
        //Debug.Break();
    }
}
