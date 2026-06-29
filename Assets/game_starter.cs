using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class game_starter : MonoBehaviour
{
    public join_room joiner;
    public InputField name_input;
    public Button multiplayer_button;
    public Button sandbox_button;
    public GameObject go_credits;

    private void Start()
    {
        name_input.text = AAA.username;
    }

    public void startgame(string username)
    {
        join_room.room_name = "coop";
        //AAA.username = username;
        AAA.username = name_input.text;
        AAA.write_data();

        multiplayer_button.gameObject.SetActive(false);
        Invoke("enable_button", 5);

        joiner.doeverything();
    }
    public void sandbox(string username)
    {
        join_room.room_name = "sandbox";
        //AAA.username = username;
        AAA.username = name_input.text;
        AAA.write_data();

        sandbox_button.gameObject.SetActive(false);
        Invoke("enable_button", 5);

        joiner.doeverything();
    }

    public void offline()
    {
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
        }
        AAA.username = name_input.text;
        AAA.write_data();
        SceneManager.LoadScene("SampleScene");
    }

    public void enable_button()
    {
        multiplayer_button.gameObject.SetActive(true);
        sandbox_button.gameObject.SetActive(true);
        if (SceneManager.GetActiveScene().name == "join room") PhotonNetwork.Disconnect();
    }

    public void go_potions()
    {
        SceneManager.LoadScene("potions");
    }
    public void go_shop()
    {
        SceneManager.LoadScene("tech tree");
    }
    public void settings()
    {

    }
    public void quit()
    {
        Application.Quit();
    }
    public void credits()
    {
        go_credits.SetActive(true);
    }
}
