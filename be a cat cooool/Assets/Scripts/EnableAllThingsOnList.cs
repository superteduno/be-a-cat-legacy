using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableAllThingsOnList : MonoBehaviour
{
    public List<GameObject> ObjectsToEnable;
    public List<GameObject> ObjectsToDisable;


    public void OnTriggerEnter()
{
     new WaitForSeconds(1);
foreach (var objEnable in  ObjectsToEnable)
{
     objEnable.SetActive(true);
}
}


    public void OnTriggerExit()
{
     new WaitForSeconds(1);
foreach (var objEnable in  ObjectsToDisable)
{
     objEnable.SetActive(false);
}
}


}