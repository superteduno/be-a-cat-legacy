using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.Events;
using TMPro;

public class JoinNewServerOnCCUReached : MonoBehaviourPunCallbacks
{
    
    public TextMeshPro ServerDisplay;
    public Server[] servers;

    [Serializable]
    public class Server
    {
        public string appId;
        public string VoiceId;
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        if (cause == DisconnectCause.MaxCcuReached && servers.Length > 0)
        {
            Debug.LogWarning("Main Server Full Using Backup Servers");
            int randomServer = UnityEngine.Random.Range(0, servers.Length);
            PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime = servers[randomServer].appId;
            PhotonNetwork.PhotonServerSettings.AppSettings.AppIdVoice = servers[randomServer].VoiceId;
            PhotonNetwork.ConnectUsingSettings();
            ServerDisplay.text = "Connected to 2nd servers";
        }
    }
}
