using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class planes_available : MonoBehaviour
{
    public Image img;
    public Text text;
    public enable_controls enbl_ctrls;
    public RectTransform rect;

    public float til_free;

    public GameObject message;
    public AudioSource sound;

    void Start()
    {
        if(!rect) rect = GetComponent<RectTransform>();
        if(!enbl_ctrls) enbl_ctrls = GetComponentInParent<enable_controls>();
        if(!img) img = GetComponent<Image>();
        if(!text) text = GetComponentInChildren<Text>();
        if(!sound) sound = GetComponent<AudioSource>();
        til_free = Random.Range(240, 360);
        //til_free = 10;
        message.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        visuals();
        give_free();
    }

    public void visuals()
    {
        if (enbl_ctrls.inTank || enbl_ctrls.stats)
        {
            rect.anchoredPosition= new Vector2(250,100);
        }
        else
        {
            rect.anchoredPosition = new Vector2(0, 50);
        }

        if(AAA.planes <= 0)
        {
            img.color = new Color(1, 1, 1, 0.25f);
            text.color = new Color(1, 1, 1, 0.25f);
        }
        else
        {
            img.color = Color.white;
            text.color = Color.white;
        }

        rect.localScale = Vector3.Lerp(rect.localScale, Vector3.one, Time.deltaTime*2);
        text.text = "x"+AAA.planes;
    }

    public void give_free()
    {
        til_free -= Time.deltaTime;
        if(til_free <= 0)
        {
            til_free = Random.Range(240, 360);
            GIVE();
        }
    }
    
    public void GIVE()
    {
        AAA.planes ++;
        AAA.write_data();
        rect.localScale = Vector3.one * 2;
        sound.volume = AAA.sfx_vol * 0.5f;
        sound.Play();
        if(AAA.planes == 1) Invoke("show_text", 2); //show alert text if player had zero planes available until now
    }

    public void show_text()
    {
        message.SetActive(true);
        Invoke("hide_text", 3);
    }
    public void hide_text()
    {
        message.SetActive(false);
    }
}
