using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MESSAGES : MonoBehaviour
{
    public static Transform og_transform;
    void Start()
    {
        og_transform = transform;
        if (AAA.coin_message == 1)
        {
            WRITE("You received a coin!");
            AAA.coin_message = 0;
            AAA.write_data();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    public static void WRITE(string to_write)
    {
        GameObject new_message = Instantiate(Resources.Load<GameObject>("message"), og_transform);
        new_message.GetComponent<Text>().text = to_write;
    }
}
