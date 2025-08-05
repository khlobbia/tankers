using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class reload_text_script : MonoBehaviour
{
    public Text text;
    public float time_left;
    void Start()
    {
        text.enabled = false;
        time_left = 0;
        if(!text) text = GetComponent<Text>();
    }

    public void reload(float reload_time){
        time_left = reload_time + 1;
        CancelInvoke();
        show_reload();
    }

    public void show_reload()
    {
        time_left--;
        if(time_left>=0){
            text.text = "RELOADING..."+(int)time_left;
            if(time_left==0 && !Input.GetKey(KeyCode.Mouse0))  text.text = "READY";
            text.enabled = true;
            Invoke("show_reload", 1);
        }else{
            text.enabled = false;
        }
        
    }
}
