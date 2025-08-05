using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class single_message : MonoBehaviour
{
    public Text text;
    public RectTransform rect;
    public AudioSource sound;
    public float timer = 0;
    void Start()
    {
        if (!text) text = GetComponent<Text>();
        if (!rect) rect = GetComponent<RectTransform>();
        if (!sound) sound = GetComponent<AudioSource>();
        sound.volume = AAA.sfx_vol;
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer < 5)
        {
            rect.anchoredPosition = new Vector2(0, Mathf.Lerp(-50, 100, timer));
        }
        else
        {
            rect.anchoredPosition = new Vector2(0, Mathf.Lerp(100, -50, timer-5));
        }
        if (timer >= 6)
        {
            Destroy(gameObject);
        }
    }
}
