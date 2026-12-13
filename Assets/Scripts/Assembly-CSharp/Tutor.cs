using System.Collections;
using UnityEngine;

public class Tutor : MonoBehaviour
{
	public AudioManager audMan;

	public SoundObject speech;

	public bool quitOnEnd;

	public bool menuOnEnd;

	public bool party;

	private bool started;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			Activate();
		}
	}

	private void Activate()
	{
		if (!started)
		{
			audMan.QueueAudio(speech);
			started = true;
			StartCoroutine(WaitForSpeech());
			if (party && !Singleton<PlayerFileManager>.Instance.CheatsActive)
			{
				Singleton<PlayerFileManager>.Instance.flags[2] = true;
				Singleton<PlayerFileManager>.Instance.Save();
				Singleton<AchievementManager>.Instance.Set(Achievement.partySecret, status: true);
			}
		}
	}

	private IEnumerator WaitForSpeech()
	{
		yield return null;
		while (audMan.IsPlaying || Time.timeScale == 0f)
		{
			yield return null;
		}
		if (quitOnEnd)
		{
			Application.Quit();
			yield return null;
			Singleton<CoreGameManager>.Instance.Quit();
		}
		if (menuOnEnd)
		{
			Singleton<CoreGameManager>.Instance.Quit();
		}
	}
}
