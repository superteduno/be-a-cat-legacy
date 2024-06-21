using UnityEngine;

public class Disable : MonoBehaviour
{
	public GameObject objectDisable;

	private void OnTriggerEnter()
	{
		new WaitForSeconds(1f);
		objectDisable.SetActive(value: false);
	}

	private void OnTriggerExit()
	{
		new WaitForSeconds(1f);
		objectDisable.SetActive(value: false);
	}
}
