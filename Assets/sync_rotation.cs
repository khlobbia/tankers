using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class sync_rotation : MonoBehaviourPunCallbacks, IPunObservable
{
    public bool sync_x;
    public bool sync_y;
    public bool sync_z;
    [HideInInspector] public int received_x;
    [HideInInspector] public int received_y;
    [HideInInspector] public int received_z;


    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            if (sync_x) stream.SendNext((int)transform.localEulerAngles.x);
            if (sync_y) stream.SendNext((int)transform.localEulerAngles.y);
            if (sync_z) stream.SendNext((int)transform.localEulerAngles.z);
        }
        else
        {
            Vector3 new_angle = Vector3.zero;
            if (sync_x) new_angle.x = (int)stream.ReceiveNext();
            if (sync_y) new_angle.y = (int)stream.ReceiveNext();
            if (sync_z) new_angle.z = (int)stream.ReceiveNext();
            transform.localEulerAngles = new_angle;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
