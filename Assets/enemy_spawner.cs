using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class enemy_spawner : MonoBehaviour
{
    public timer le_timer;
    void Start()
    {
        if (PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.Name == "sandbox")
        {
            Destroy(gameObject);
            return;
        }
        if (!le_timer) le_timer = FindAnyObjectByType<timer>();
        InvokeRepeating("spawn_new_tanks", 3, 10);
        InvokeRepeating("spawn_new_people", 1, 60);
        starting_tanks();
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
    public void starting_tanks()
    {
        if (PhotonNetwork.IsMasterClient || !PhotonNetwork.IsConnected)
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
        }
    }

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
        if (enable_controls.ALL_PEOPLE.Length <= 20 + (playercount-1) * 8)
        {
            int spawn_amt = Random.Range(1, 8);
            Vector3 spawnpos = new Vector3(Random.Range(-200, 200), 10, Random.Range(300, 600));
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
                }
            }
        }
        
        enable_controls.REFRESH_TANKLIST();
    }
    
}
