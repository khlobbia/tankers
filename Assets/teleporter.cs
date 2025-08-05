using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class teleporter : MonoBehaviour
{
    public Vector3 teleport_to;
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<tank_stats>())
        {
            GameObject tank = other.GetComponentInParent<tank_stats>().gameObject;
            tank.transform.position = teleport_to;
        }
    }
}
