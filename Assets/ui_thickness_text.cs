using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ui_thickness_text : MonoBehaviour
{
    public Text text;
    public GameObject ACTIVE_OBJ;//the controls object (eg GUNNER_CTRLS) that is active or not depending on if the person is controlling it. InvokeRepeating stays active even when the oject is disabled, so making sure to not send raycasts when not controlling the tank
    public GameObject aim_obj;
    public gun_script gun;
    [HideInInspector] public float pen;
    public Image gradient_img;


    private void OnEnable() {
        text.text = "";
        text.color = Color.red;
        gradient_img.enabled = false;
    }
    private void Awake() {
        InvokeRepeating("check_thickness", 0.1f, 0.1f);
        text = GetComponent<Text>();
        pen = gun.pen;
    }

    public void check_thickness(){

        if(!ACTIVE_OBJ.activeSelf) return;

        if(gradient_img)gradient_img.enabled = true;
        RaycastHit hit;
        bool didHit = Physics.Raycast(aim_obj.transform.position, aim_obj.transform.forward, out hit, 10000);

        if(didHit && hit.collider)
        {
            if(hit.collider.GetComponent<armor>()){
                //hit armor
                float penangle = Vector3.Angle(hit.normal, -aim_obj.transform.forward);
                float relative_thickness = hit.collider.GetComponent<armor>().thickness / Mathf.Cos(Mathf.Deg2Rad * penangle);

                if(relative_thickness>0){
                    text.text = (int)relative_thickness+"mm";

                    float penchance = pen / relative_thickness;
                    Color textcol = new Color(0, 0, 0);
                    textcol.r = 1- penchance;
                    textcol.g = penchance;
                    text.color = textcol;
                }else{
                    text.text = "--mm";
                    text.color = Color.green;
                }
            } else{
                //hit something that has no armor- can be terrain
                //text.text = "--";
                text.text = "";
                text.color = Color.gray;
                gradient_img.enabled = false;
            }
            
        } else{
            //hit nothing
            text.text = "";
            gradient_img.enabled = false;
        }
    }
}
