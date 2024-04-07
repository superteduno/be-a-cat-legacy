using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class networktrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Join();
    }

    void Join() {
        PhotonNetwork.JoinRandomOrCreateRoom();
    }
}