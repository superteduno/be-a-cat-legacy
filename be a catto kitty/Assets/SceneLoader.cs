using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
	[Header("dont be a poo and steal ze scropt it was made by elliottophat")]
	public string SceneToLoad;

	public void OnTriggerEnter()
	{
		new WaitForSeconds(1f);
		SceneManager.LoadScene(SceneToLoad);
		
	}

}
