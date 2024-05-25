using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapLoadersV2 : MonoBehaviour
{
    // DON'T STEAL THIS SCRIPT!!!!

    [Header("Script made by vixmerr Give credits")]
    public GameObject MapEnable;
    public GameObject MapDisable;
    public GameObject MapDisable2;

    private void OnTriggerEnter(Collider other)
    {
        MapEnable.SetActive(true);
        MapDisable.SetActive(false);
        MapDisable2.SetActive(false);
    }
}
