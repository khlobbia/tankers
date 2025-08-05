using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class cart_script : MonoBehaviour, IPunObservable
{
    public bool touching;
    public LineRenderer rail;
    public int progress;
    public PhotonView view;

    public GameObject WIN;

    [HideInInspector] public bool destroyed;
    void Start()
    {
        if (PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.Name == "sandbox")
        {
            Destroy(this);
            return;   
        }
        touching = false;
        progress = 1;
        if (!view) view = GetComponent<PhotonView>();
        Invoke("take_ownership", 1);
        Invoke("stop_cart", 1);
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(progress);
        }
        else
        {
            progress = (int)stream.ReceiveNext();
        }
    }


    // Update is called once per frame
    void Update()
    {

        if (touching && (PhotonNetwork.IsMasterClient || !PhotonNetwork.IsConnected) && progress < rail.positionCount)
        {
            transform.LookAt(rail.GetPosition(progress));
            transform.forward = new Vector3(transform.forward.x, 0, transform.forward.z);
            transform.position += transform.forward * Time.deltaTime * 3 * 1;

            Vector3 railpos = rail.GetPosition(progress); railpos.y = 0;
            Vector3 cartpos = transform.position; cartpos.y = 0;
            if (Vector3.Distance(railpos, cartpos) < 1) progress++;

        }

        if (progress >= rail.positionCount && (view.IsMine || !PhotonNetwork.IsConnected) && !destroyed) { win(); }
        //if (progress >= 2 && (view.IsMine || !PhotonNetwork.IsConnected) && !destroyed) { win(); }
    }
    private void OnTriggerStay(Collider other)
    {
        if (touching) return;

        tank_stats looking_tank = other.GetComponentInParent<tank_stats>();
        if (looking_tank && !looking_tank.enemy)
        {
            touching = true;
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (!touching) return;

        tank_stats looking_tank = other.GetComponentInParent<tank_stats>();
        if (looking_tank && !looking_tank.enemy)
        {
            touching = false;
        }
    }


    public void take_ownership()
    {
        if (PhotonNetwork.IsMasterClient && !view.IsMine)
        {
            view.RequestOwnership();
        }
        Invoke("take_ownership", 1);
    }
    public void stop_cart()
    {
        if (PhotonNetwork.IsMasterClient || !PhotonNetwork.IsConnected)
        {
            touching = false;
        }
        Invoke("stop_cart", 1);
    }


    public void win()
    {
        WIN.SetActive(true);

        destroyed = true;
        PhotonNetwork.Destroy(view);
    }
}
