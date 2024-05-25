using UnityEngine;

public class IDKLOL : MonoBehaviour
{
	public GameObject objectEnable;

	public void OnTriggerEnter()
	{
		objectEnable.SetActive(value: true);
	}

	public void OnTriggerExit()
	{
		objectEnable.SetActive(value: false);
	}
}
