using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class achievement_slider : MonoBehaviour
{
    public int type;
    public int current_progress;
    public int current_goal;
    public string message;

    public Text title_text;
    public Text progress_text;
    public Slider slider;
    public bool updating=true;

    void Start()
    {
        updating = true;
        if(!slider) slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        update_numbers();
    }

    void OnEnable()
    {
        AAA.write_data();
        AAA.read_data();
    }
    public void update_numbers()
    {
        if(!updating)return;

        switch (type)
        {
            case 0:
                current_progress = (int)ACHIEVEMENTS.ach_cart.current_progress;
                current_goal = (int)ACHIEVEMENTS.ach_cart.current_goal;
                message = "Push the cart for "+current_goal+" seconds";
                break;
            case 1:
                current_progress = (int)ACHIEVEMENTS.ach_drive.current_progress;
                current_goal = (int)ACHIEVEMENTS.ach_drive.current_goal;
                message = "Drive "+current_goal+"m";
                break;
            case 2:
                current_progress = (int)ACHIEVEMENTS.ach_tanks.current_progress;
                current_goal = (int)ACHIEVEMENTS.ach_tanks.current_goal;
                message = "Destroy "+current_goal+" tanks";
                break;
            case 3:
                current_progress = (int)ACHIEVEMENTS.ach_infantry.current_progress;
                current_goal = (int)ACHIEVEMENTS.ach_infantry.current_goal;
                message = "Kill "+current_goal+" infantry";
                break;
        }

        title_text.text = message;
        progress_text.text = current_progress+"/"+current_goal;
        slider.minValue = 0;
        slider.maxValue = current_goal;
        slider.value = current_progress;
    }
}
