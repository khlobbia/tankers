using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class objectives_menu : MonoBehaviour
{
    public GameObject canvas;
    public CursorLockMode mouselock_before_opening;
    public static bool objectives_menu_active;
    void Start()
    {
        if(!canvas) canvas = GetComponentInChildren<Canvas>().gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        objectives_menu_active = canvas.activeSelf;
        
        if (Input.GetKeyDown(KeyCode.Tab) && !settings_script.settings_active)
        {
            toggle_menu();
        }
    }

    public void toggle_menu()
    {
        openclose_menu(!canvas.activeSelf);
    }
    public void openclose_menu(bool open)
    {
        canvas.SetActive(open);
        if (open)
        {
            mouselock_before_opening = Cursor.lockState;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.lockState = mouselock_before_opening;
            if(AAA.GAMEOVER) Cursor.lockState = CursorLockMode.None;
            if (GameObject.FindObjectOfType<enable_controls>() && !GameObject.FindObjectOfType<enable_controls>().inTank) Cursor.lockState = CursorLockMode.None;
        }
    }
}
