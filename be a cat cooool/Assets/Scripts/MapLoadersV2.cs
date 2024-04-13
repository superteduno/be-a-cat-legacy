using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapLoadersV2 : MonoBehaviour
{
    // DON'T STEAL THIS SCRIPT!!!!

    [Header("Script made by vixmerr Give credits")]
    public GameObject MapEnable;
    public GameObject MapDisable;

    private void OnTriggerEnter(Collider other)
    {
        MapEnable.SetActive(true);
        MapDisable.SetActive(false);
    }
}
