using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class armor : MonoBehaviour
{
    public float thickness;
    public bool isTrack;
    private void Awake() {
        gameObject.layer = LayerMask.NameToLayer("ARMOR");
    }
}
