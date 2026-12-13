using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTimer : MonoBehaviour
{
	public string scene;

	public float initialTime = 5f;

	private float time;

	private void Start()
	{
		time = initialTime;
	}

	private void Update()
	{
		time -= Time.unscaledDeltaTime;
		if (!(time <= 0f))
		{
			return;
		}
		if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
		{
			Singleton<PlayerFileManager>.Instance.SetDefaultControls();
			Debug.Log("Control held on start. Resetting controls.");
		}
		if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
		{
			Singleton<PlayerFileManager>.Instance.SetDefaults();
			Singleton<PlayerFileManager>.Instance.UpdateResolution();
			if (Singleton<PlayerFileManager>.Instance.vsync)
			{
				QualitySettings.vSyncCount = 1;
			}
			else
			{
				QualitySettings.vSyncCount = 0;
			}
			Singleton<PlayerFileManager>.Instance.Save();
			Debug.Log("Alt held on start. Resetting settings.");
		}
		SceneManager.LoadScene(scene);
	}
}
