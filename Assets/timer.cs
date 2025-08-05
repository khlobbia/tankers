using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class timer : MonoBehaviourPunCallbacks
{
    public int max_time;//seconds
    public float time;
    [HideInInspector]public PhotonView view;
    public UnityEngine.UI.Text timer_text;

    public GameObject lose;
    void Start()
    {
        if (PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.Name == "sandbox")
        {
            print("DESTROYUED");
            Destroy(this);
            return;
        }
        time = max_time;
        view = GetComponent<PhotonView>();
    }

    // Update is called once per frame
    void Update()
    {
        if (AAA.GAMEOVER) { Destroy(gameObject); return; }

        time -= Time.deltaTime;

        timer_text.enabled = true;
        timer_text.text = "";
        if(time >=600){
            timer_text.text+=(int)(time/60);
            timer_text.text+=":";
        } else{
            timer_text.text+="0";
            timer_text.text += (int)(time/60);
            timer_text.text += ":";
        }
        if(time % 60 >=10){
            timer_text.text+=(int)(time%60);
        }else{
            timer_text.text+="0";
            timer_text.text+=(int)(time%60);
        }

        if(time <= 0){
            timer_text.enabled= false;
            time = 99999;
            END_GAME();
        }
    }
    public override void OnPlayerEnteredRoom(Player player){
        if(!PhotonNetwork.IsMasterClient)return;

        view.RPC("update_time", RpcTarget.All, (int)time);
    }
    [PunRPC]public void update_time(int new_time){
        time = new_time;
    }


    public void END_GAME(){
        if(PhotonNetwork.IsMasterClient){
            //PhotonNetwork.DestroyAll();
        }
        AAA.GAMEOVER = true;
        AAA.LOST = true;
        if(lose)lose.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        tank_driving_script[] drivers = GameObject.FindObjectsOfType<tank_driving_script>();
        for(int i = 0; i < drivers.Length;i++){Destroy(drivers[i]);}
        gun_script[] gunners = GameObject.FindObjectsOfType<gun_script>();
        foreach(gun_script i in gunners) Destroy(i);
        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.CurrentRoom.IsVisible = false;
        PhotonNetwork.LeaveRoom();
        Destroy(gameObject);
    }
}
