using System.Collections;
using UnityEngine;

public class ChallengeWin : MonoBehaviour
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
		bg.SetActive(value: true);
		audMan.QueueAudio(sound);
		StartCoroutine(Delay());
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
		float time = 5f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		bg.SetActive(value: false);
		time = 2f;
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
