using UnityEngine;

public class DiscordButton : MonoBehaviour
{
	public string DiscordLink;
	public void OnTriggerEnter()

	{
		new WaitForSeconds(1f);
		Application.OpenURL(DiscordLink);
	}

	public void OnTriggerExit()
	{
		new WaitForSeconds(1f);
	}
}
