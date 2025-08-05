using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class music_script : MonoBehaviour
{
    
    public bool for_menu;
    public AudioSource sound;
    void Start()
    {
        if (!sound) sound = GetComponent<AudioSource>();
        
        if (for_menu)
        {
            if (GameObject.FindObjectsOfType<music_script>().Length > 1) Destroy(gameObject);
            DontDestroyOnLoad(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        sound.volume = AAA.music_vol;
        if (for_menu)
        {
            if (SceneManager.GetActiveScene().name == "SampleScene") Destroy(gameObject);
        }
    }
}
