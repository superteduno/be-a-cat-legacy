using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class crashontouch : MonoBehaviour
{


    public void OnTriggerEnter()
    {

       Application.Quit();
    }

}