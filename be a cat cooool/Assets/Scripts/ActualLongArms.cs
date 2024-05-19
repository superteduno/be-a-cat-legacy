using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GorillaLocomotion;

public class ActualLongArms : MonoBehaviour
{
    private void OnEnable()
    {
        Vector3 offset = new Vector3(0f, 0f, 0.45f);
        Player.Instance.leftHandOffset = offset;
        Player.Instance.rightHandOffset = offset;
    }
    private void OnDisable()
    {
        Player.Instance.leftHandOffset = Vector3.zero;
        Player.Instance.rightHandOffset = Vector3.zero;
    }
}
