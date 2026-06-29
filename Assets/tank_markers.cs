using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class tank_markers : MonoBehaviour
{
    public Text text;
    [HideInInspector]public chat_script enbl_ctrls;
    void Start()
    {
        if(!enbl_ctrls) enbl_ctrls = GetComponentInParent<chat_script>();
        if (!text) text = GetComponent<Text>();
        text.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H) && !enbl_ctrls.chatting)
        {
            AAA.markers_disabled = !AAA.markers_disabled;
            text.text = "TANK MARKERS ARE ";
            if (AAA.markers_disabled)
            {
                text.text += "HIDDEN";
            }
            else
            {
                text.text += "VISIBLE";
            }
            text.text += "\nPRESS H TO CHANGE";
            Invoke("hide_text", 5);
            text.enabled = true;
        }
    }
    public void hide_text()
    {
        text.enabled = false;
    }
}
