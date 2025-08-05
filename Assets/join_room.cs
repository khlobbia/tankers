using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class join_room : MonoBehaviourPunCallbacks
{
    public static string room_name;
    bool player_wants_to_join;
    public void doeverything()
    {
        player_wants_to_join = true;
        if (PhotonNetwork.IsConnected && PhotonNetwork.InLobby)
        {
            create_or_join();
            print("1");
            return;
        }
        else if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.JoinLobby();
            print("2");
        }
        else
        {
            PhotonNetwork.ConnectUsingSettings();
            print("3");
        }

    }
    private void Awake()
    {
        //PhotonNetwork.ConnectUsingSettings();
    }

    private void Start()
    {
        player_wants_to_join = false;
    }


    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }
    public override void OnJoinedLobby()
    {
        print("joined lobby");
        if (!player_wants_to_join) return;
        create_or_join();
    }
    public override void OnJoinedRoom()
    {
        print(PhotonNetwork.CurrentRoom.PlayerCount - 1 + " other players online.");
        PhotonNetwork.LoadLevel("SampleScene");
    }

    public void create_or_join()
    {
        if (room_name == "") room_name = "coop";

        print("joining room");
        PhotonNetwork.JoinOrCreateRoom(room_name, new Photon.Realtime.RoomOptions(), Photon.Realtime.TypedLobby.Default);
        return;

        if (PhotonNetwork.CountOfRooms == 0)
        {
            print("reacting");
            PhotonNetwork.CreateRoom(room_name);
        }
        else
        {
            print("joining");
            PhotonNetwork.JoinRoom(room_name);
            //PhotonNetwork.JoinRandomRoom();
        }
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        print("failed: \n" + message);
    }
}
