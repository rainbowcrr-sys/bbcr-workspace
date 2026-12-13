using System.Collections;
using UnityEngine;

public class Ambience : MonoBehaviour
{
	private EnvironmentController ec;

	public AudioManager audMan;

	public SoundObject[] sounds = new SoundObject[0];

	private Vector3 pos = new Vector3(0f, 5f, 0f);

	public float minDelay = 90f;

	public float maxDelay = 300f;

	public void Initialize(EnvironmentController ec)
	{
		this.ec = ec;
		StartCoroutine(Timer());
	}

	private IEnumerator Timer()
	{
		float time = Random.Range(minDelay, maxDelay);
		while (true)
		{
			if (time > 0f)
			{
				time -= Time.deltaTime * ec.EnvironmentTimeScale;
				yield return null;
				continue;
			}
			time = Random.Range(minDelay, maxDelay);
			pos.x = Random.Range(0, ec.levelSize.x * 10) + 5;
			pos.z = Random.Range(0, ec.levelSize.z * 10) + 5;
			base.transform.position = pos;
			audMan.PlayRandomAudio(sounds);
			yield return null;
			while (audMan.IsPlaying)
			{
				yield return null;
			}
		}
	}
}
