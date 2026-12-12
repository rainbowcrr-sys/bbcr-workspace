using System.Collections;
using UnityEngine;

public class Dabber : MonoBehaviour
{
	public SpriteRenderer renderer;

	public Sprite DAB;

	public AudioSource aud;

	private float time;

	private bool dabbed;

	private bool dabbedAgain;

	private void Update()
	{
		if (dabbed)
		{
			if (renderer.isVisible)
			{
				time += Time.deltaTime;
				if (time >= 1f && !dabbedAgain)
				{
					aud.Play();
					StartCoroutine(QuitSoon());
					dabbedAgain = true;
				}
			}
		}
		else
		{
			if (!renderer.isVisible)
			{
				time += Time.deltaTime;
			}
			else
			{
				time = 0f;
			}
			if (time > 3f)
			{
				dab();
			}
		}
	}

	private void dab()
	{
		dabbed = true;
		renderer.sprite = DAB;
		time = 0f;
	}

	private IEnumerator QuitSoon()
	{
		yield return null;
		while (aud.isPlaying)
		{
			base.transform.position += Vector3.up * Random.Range(-0.3f, 0.3f) + Vector3.right * Random.Range(-0.3f, 0.3f);
			yield return null;
		}
		Singleton<CoreGameManager>.Instance.Quit();
	}
}
