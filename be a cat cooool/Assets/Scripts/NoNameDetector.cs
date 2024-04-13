using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoNameDetector : MonoBehaviour
{
    public NameScript NameScript;
    public GameObject ObjectToToggle;
    public GameObject ObjectToToggle2;

    void Update()
    {
        if(NameScript.NameVar == "")
        {
            ObjectToToggle.SetActive(true);
            ObjectToToggle2.SetActive(false);
        }
        else
        {
            ObjectToToggle.SetActive(false);
            ObjectToToggle2.SetActive(true);
        }
    }
}
