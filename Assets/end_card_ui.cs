using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class end_card_ui : MonoBehaviourPunCallbacks
{
    public Text scoreboard;
    public Text damageboard;
    public AudioSource sound;
    private void Awake()
    {
        //doesnt work because "awake" and "start" are called at same time as "OnEnable." It's best to avoid resetting the scoreboard texts during that time, because other player's scores (recieved from RPCs) may be overriden.

        /*scoreboard.text = "Total Scores:\n";
        damageboard.text = "Damage:\n";*/
    }
    void Start()
    {
        if (!sound) sound = GetComponent<AudioSource>();
        sound.volume = AAA.music_vol;
    }

    // Update is called once per frame
    void Update()
    {
        sound.volume = AAA.music_vol;
    }
    private new void OnEnable()
    {
        AAA.write_data();
        Cursor.lockState = CursorLockMode.None;

        string new_line = AAA.username + " - " + (int)AAA.SCORE + "\n";
        photonView.RPC("add_score", RpcTarget.OthersBuffered, new_line);
        scoreboard.text += new_line;

        string new_line2 = AAA.username + " - " + AAA.DAMAGE + "\n";
        photonView.RPC("add_dmg", RpcTarget.OthersBuffered, new_line2);
        damageboard.text += new_line2;
    }

    public void return_to_main_menu()
    {
        SceneManager.LoadScene("results");
    }

    [PunRPC]
    public void add_score(string line)
    {
        scoreboard.text += line;
    }

    [PunRPC]
    public void add_dmg(string line)
    {
        damageboard.text += line;
    }
}
