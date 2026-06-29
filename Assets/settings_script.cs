using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class settings_script : MonoBehaviour
{
    public static bool settings_active;
    public GameObject everything;
    public CursorLockMode mouselock_before_settings;
    public Text current_sens;
    public Slider sliderSens;
    public Slider sliderMaster;
    public Slider sliderMusic;
    public Slider sliderSfx;
    void Start()
    {
        settings_active = false;
        everything.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //print(Cursor.lockState);
        if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().name!="join room")
        {
            esc_pressed();
        }
    }

    public void esc_pressed()
    {
        settings_active = !settings_active;
            everything.SetActive(settings_active);
            if (settings_active)
            {
                mouselock_before_settings = Cursor.lockState;
                Cursor.lockState = CursorLockMode.None;
                EventSystem.current.SetSelectedGameObject(null);


                current_sens.text = "" + ((int)(AAA.mouse_sens * 10)) / 10f;
                if (AAA.mouse_sens % 1 < 0.1f) current_sens.text = "" + (int)AAA.mouse_sens + ".0";
                if (current_sens.text == "2.0") current_sens.text += " (default)";
                sliderSens.value = AAA.mouse_sens;
                sliderMaster.value = AAA.master_vol;
                sliderMusic.value = AAA.music_vol;
                sliderSfx.value = AAA.sfx_vol;

            }
            else
            {
                AAA.write_data();
                Cursor.lockState = mouselock_before_settings;
                if(AAA.GAMEOVER) Cursor.lockState = CursorLockMode.None;
                if (GameObject.FindObjectOfType<enable_controls>() && !GameObject.FindObjectOfType<enable_controls>().inTank) Cursor.lockState = CursorLockMode.None;
            }
    }

    public void go_home()
    {
        AAA.write_data();
        if (PhotonNetwork.IsConnected)
        {
            //PhotonNetwork.CurrentRoom.IsOpen = false;
            //PhotonNetwork.CurrentRoom.IsVisible = false;
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.Disconnect();
        }
        SceneManager.LoadScene("join room");
    }
    public void quit()
    {
        Application.Quit();
    }

    public void set_sens(float new_sens)
    {
        AAA.mouse_sens = new_sens;
        current_sens.text = "" + ((int)(AAA.mouse_sens * 10)) / 10f;
        if (AAA.mouse_sens % 1 < 0.1f) current_sens.text = "" + (int)AAA.mouse_sens + ".0";
        if (current_sens.text == "2.0") current_sens.text += " (default)";
    }
    public void set_master_vol(float new_vol)
    {
        AAA.master_vol = new_vol;
    }
    public void set_music_vol(float new_music)
    {
        AAA.music_vol = new_music;
    }
    public void set_sfx_vol(float new_sfx)
    {
        AAA.sfx_vol = new_sfx;
    }
}
