using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class techtree_button_script : MonoBehaviour
{
    public tank_stats assigned_stats;
    public RectTransform rect;
    public Text text;
    public Button button;
    public Image img;
    public Color unowned_color;
    public Color owned_color;
    public GameObject locked;
    void Start()
    {
        if (!rect) rect = GetComponent<RectTransform>();
        if (!text) text = GetComponent<Text>();
        if (!button) button = GetComponent<Button>();
        if (!img) img = GetComponent<Image>();


        button.onClick.AddListener(clicked_tank);
        unowned_color = new Color(1, 0, 0, 0.1f);
        owned_color = new Color(0, 0, 0, 0.05f);
        img.color = unowned_color;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 newpos = Camera.main.WorldToScreenPoint(assigned_stats.transform.position);
        newpos.x -= Screen.width / 2; newpos.y -= Screen.height / 2;
        newpos.y -= 50 * Screen.height / 1200;
        rect.anchoredPosition = newpos;
        rect.localScale = Vector3.one * Screen.width / 1920;

        text.text = assigned_stats.TANK_NAME;

        set_color();
    }

    public void clicked_tank()
    {
        techtree_selection_script cams = FindAnyObjectByType<techtree_selection_script>();
        cams.zoom_to_tank(assigned_stats);

        techtree_buy_script buy_button = FindAnyObjectByType<techtree_buy_script>();
        buy_button.set_tank(assigned_stats);
    }

    public void set_color()
    {
        if (!assigned_stats) return;

        if (AAA.owned_tanks.Contains(assigned_stats.TANK_NAME))
        {
            img.color = owned_color;
            locked.SetActive(false);
        }
        else
        {
            img.color = unowned_color;
            locked.SetActive(true);
        }
    }
}
