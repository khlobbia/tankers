using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class chat_script : MonoBehaviourPunCallbacks
{
    public bool chatting;
    public Text chatText;
    public InputField input;
    public PhotonView view;
    [HideInInspector] public float hide_chat_in;
    void Start()
    {
        chatting = false;
        chatText.text = "";
        input.text = "";
        chatText.enabled = false;
        input.gameObject.SetActive(false);
        if (!view) view = GetComponent<PhotonView>();

        if (PhotonNetwork.IsConnected)
        {
            view.RPC("write_to_chat", RpcTarget.All, "[System] " + AAA.username + " joined.");
            write_to_chat("[System] " + PhotonNetwork.CurrentRoom.PlayerCount + " total players online.");
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        hide_chat_in -= Time.deltaTime;
        if (hide_chat_in <= 0)
        {
            chatText.enabled = false;
        }
        else
        {
            chatText.enabled = true;
        }
        if (Input.GetKeyDown(KeyCode.Return))
        {

            if (!chatting || input.text.Length < 1)
            {
                chatting = !chatting;
                input.gameObject.SetActive(chatting);
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(input.gameObject);
            }
            else
            {
                string to_write = AAA.username + ": " + input.text;
                view.RPC("write_to_chat", RpcTarget.All, to_write);
                input.text = "";
                input.gameObject.SetActive(false);

                chatting = false;
            }
        }


        chat();
    }

    [PunRPC]
    public void write_to_chat(string newline)
    {
        hide_chat_in = 5;
        chatText.text = newline + "\n" + chatText.text;
    }

    public void chat()
    {
        if (!chatting) { input.gameObject.SetActive(false); return; }

        hide_chat_in = 5;


    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        view.RPC("write_to_chat", RpcTarget.All, "[System] Player disconnected.");
    }
}
