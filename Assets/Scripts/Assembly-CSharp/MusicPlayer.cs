using System.Collections;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
	[SerializeField]
	private string track = "title";

	[SerializeField]
	private bool playOnStart;

	[SerializeField]
	private bool loop = true;

	private void Start()
	{
		if (playOnStart)
		{
			StartCoroutine(StartDelay());
		}
	}

	private IEnumerator StartDelay()
	{
		yield return null;
		Singleton<MusicManager>.Instance.PlayMidi(track, loop: true);
		Singleton<MusicManager>.Instance.SetLoop(loop);
	}
}
