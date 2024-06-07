using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using easyInputs;

public class CameraMod : MonoBehaviour
{
    public GameObject ActualCamera;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (EasyInputs.GetTriggerButtonDown(EasyHand.RightHand))
        {
            ActualCamera.SetActive(true);
        }

        if (EasyInputs.GetTriggerButtonDown(EasyHand.LeftHand))
        {
            ActualCamera.SetActive(false) ;
        }
    }
}
