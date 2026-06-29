using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class achievements_sliders_animation : MonoBehaviour
{
    public float timer; 
    public Achievement[] achievements;
    public Slider[] sliders;
    public GameObject[] completions;

    public List<achievement_slider> completed_sliders = new List<achievement_slider>();
    public List<achievement_slider> uncompleted_sliders = new List<achievement_slider>();

    public bool showed_completion;
    public AudioSource sound;

    void Start()
    {
        timer=0;
        showed_completion = false;
        achievements = ACHIEVEMENTS.achievements;
        if(sliders==null) sliders = GetComponentsInChildren<Slider>();
        if(!sound) sound = GetComponent<AudioSource>();


        for(int i = 0; i < sliders.Length; i++)
        {
            GameObject looking= sliders[i].gameObject;
            achievement_slider slider_script = looking.GetComponent<achievement_slider>();

            slider_script.update_numbers();
            slider_script.updating = false;
        }

        for(int i = 0; i < achievements.Length; i++)
        {
            if(achievements[i].current_progress > achievements[i].tracked_goal)
            {
                achievement_slider looking_slider = sliders[i].gameObject.GetComponent<achievement_slider>();
                looking_slider.slider.minValue = 0;
                looking_slider.slider.maxValue = 1;
                looking_slider.slider.value = 0;
                //completions[i].SetActive(true);
                completed_sliders.Add(looking_slider);
            }
            else
            {
                achievement_slider looking_slider = sliders[i].gameObject.GetComponent<achievement_slider>();
                //looking_slider.slider.maxValue = achievements[i].tracked_goal;
                looking_slider.slider.value = 0;
                uncompleted_sliders.Add(looking_slider);
            }
        }
    }
    public void exit()
    {
        SceneManager.LoadScene("join room");
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        animate_sliders();
        
    }

    public void animate_sliders()
    {
        if(timer < 1)return;

        foreach(achievement_slider looking in completed_sliders)
        {
            if(timer<2)looking.slider.value = timer-1;

            if(timer>=2 && !showed_completion)
            {
                looking.slider.minValue = 0;
                looking.slider.maxValue = achievements[looking.type].current_goal;
                looking.slider.value = achievements[looking.type].current_progress;
                completions[looking.type].SetActive(true);
                sound.volume = AAA.sfx_vol;
                sound.Play();
            }
        }
        if(timer>=2) showed_completion = true;
        

        if(timer < 3) return;

        foreach(achievement_slider looking in uncompleted_sliders)
        {
            looking.slider.value = Mathf.Lerp(0, achievements[looking.type].current_progress, timer-3);
            
        }
    }


}
