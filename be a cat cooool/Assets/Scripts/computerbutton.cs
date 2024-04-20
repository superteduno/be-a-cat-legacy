using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class computerbutton : MonoBehaviour
{
    public GameObject objectEnable;
    public GameObject objectDisable;


    public void OnTriggerEnter()
    {

        new WaitForSeconds(1);
        objectEnable.SetActive(true);
        objectDisable.SetActive(false);
    }


    public void OnTriggerExit()
    {
        new WaitForSeconds(1);
        objectEnable.SetActive(true);
        objectDisable.SetActive(false);
    }


}