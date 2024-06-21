using UnityEngine;

public class Enable : MonoBehaviour
{
	public GameObject objectEnable;

	public void OnTriggerEnter()
	{
		new WaitForSeconds(1f);
		objectEnable.SetActive(value: true);
	}

	public void OnTriggerExit()
	{
		new WaitForSeconds(1f);
		objectEnable.SetActive(value: true);
	}
}
