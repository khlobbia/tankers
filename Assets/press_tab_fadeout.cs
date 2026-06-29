using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class press_tab_fadeout : MonoBehaviour
{
    public float timer = 0;
    public float opacity = 0.65f;
    [HideInInspector] public Image img;
    void Start()
    {
        if(!img) img = GetComponent<Image>();
        Invoke("die", 30);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= 25)
        {
            img.color = new Color(1, 1, 1, opacity);
            opacity -= 0.2f * 0.65f * Time.deltaTime;
        }
    }

    public void die()
    {
        Destroy(gameObject);
    }
}
