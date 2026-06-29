using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class coin_canvas_Script : MonoBehaviour
{
    public Text coins_text;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        coins_text.text = ""+AAA.coins;
    }
}
