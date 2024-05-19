using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using JetBrains.Annotations;

public class AddLetter : MonoBehaviour
{
    public NameScript nameScript;
    public string Handtag;
    public string Letter;


    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == Handtag) 
        {
            nameScript.NameVar += Letter;
        }

       
             {
                PlayFabClientAPI.UpdateUserTitleDisplayName(new UpdateUserTitleDisplayNameRequest
                {
                    DisplayName = nameScript.NameVar,
                }, delegate (UpdateUserTitleDisplayNameResult result)
                {
                    Debug.Log("Display Name Changed!");
                }, delegate (PlayFabError error)
                {
                    Debug.Log("Error");
                    if (error.Error == PlayFabErrorCode.AccountBanned)
                    {
                        Application.Quit();
                    }
                });
            }
    }
    }

