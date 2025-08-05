using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class WIN : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnEnable()
    {
        hp_script[] all_hps = GameObject.FindObjectsOfType<hp_script>();
        for (int i = 0; i < all_hps.Length; i++)
        {
            all_hps[i].take_damage(1000);
        }

        enable_controls enbl = GameObject.FindAnyObjectByType<enable_controls>();
        enbl.delete_all_buttons();
        AAA.GAMEOVER = true;
        AAA.LOST = false;

        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.CurrentRoom.IsVisible = false;
        PhotonNetwork.LeaveRoom();
    }
}
