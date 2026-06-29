using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class objective_complete : MonoBehaviour
{
    public Image img;
    void Start()
    {
        if(img==null)img = GetComponent<Image>();
        img.color = Color.white;
    }

    // Update is called once per frame
    void Update()
    {
        img.color = new Color(1, 1, 1, img.color.a - Time.deltaTime*0.67f);
    }
}
