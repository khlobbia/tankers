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

    public static Vector3 CARTPOS = Vector3.zero;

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
        CARTPOS = transform.position;

        if (touching && (PhotonNetwork.IsMasterClient || !PhotonNetwork.IsConnected) && progress < rail.positionCount)
        {
            transform.LookAt(rail.GetPosition(progress));
            transform.forward = new Vector3(transform.forward.x, 0, transform.forward.z);
            transform.position += transform.forward * Time.deltaTime * 2.35f * 1; //at *3 speed, it takes about 4-5 mins to solo the cart

            Vector3 railpos = rail.GetPosition(progress); railpos.y = 0;
            Vector3 cartpos = transform.position; cartpos.y = 0;
            if (Vector3.Distance(railpos, cartpos) < 1) progress++;

        }

        if (progress >= rail.positionCount && !destroyed) { win(); }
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
        if(destroyed)return;
        
        WIN.SetActive(true);

        destroyed = true;
        Invoke("delet",1); //not deleting immediately in case other clients are lagging and don't update the position of cart to win
    }
    public void delet()
    {
        if (view.IsMine)
        {
            PhotonNetwork.Destroy(view);
        }
    }
}
