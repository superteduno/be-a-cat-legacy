using Photon.Pun;
using Photon.VR;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OfflineRig : MonoBehaviour
{
    public GameObject head;
    public GameObject hand1;
    public GameObject hand2;

    public void Update()
    {
        if(PhotonNetwork.InRoom == false)
        {
            head.SetActive(true);
            hand1.SetActive(true);
            hand2.SetActive(true);
        }

        if (PhotonNetwork.InRoom)
        {
            head.SetActive(false);
            hand1.SetActive(false);
            hand2.SetActive(false);
        }
    }
}
