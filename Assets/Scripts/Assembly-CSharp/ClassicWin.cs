using System.Collections;
using UnityEngine;

public class ClassicWin : MonoBehaviour
{
	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject sound;

	[SerializeField]
	private GameObject bg;

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void Initialize()
	{
		bg.SetActive(value: true);
		if (!Singleton<PlayerFileManager>.Instance.flags[4])
		{
			audMan.QueueAudio(sound);
		}
		StartCoroutine(Delay());
	}

	public void InitiateSelfDestruct()
	{
		StartCoroutine(SelfDestruct());
	}

	private IEnumerator SelfDestruct()
	{
		yield return null;
		while (Time.timeScale == 0f)
		{
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}

	private IEnumerator Delay()
	{
		yield return null;
		float time = 8f;
		while (audMan.IsPlaying || time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		bg.SetActive(value: false);
		time = 5f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		Singleton<CoreGameManager>.Instance.Quit();
		AudioListener.pause = true;
		yield return null;
		AudioListener.pause = false;
		Object.Destroy(base.gameObject);
	}
}
