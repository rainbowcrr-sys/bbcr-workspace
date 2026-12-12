using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DemoWinScene : MonoBehaviour
{
	public AudioSource source;

	public Animator animator;

	public Image image;

	public Sprite sprite;

	private void Update()
	{
		if (!source.isPlaying)
		{
			animator.enabled = false;
			image.sprite = sprite;
			StartCoroutine(Delay());
		}
	}

	private IEnumerator Delay()
	{
		yield return null;
		Application.Quit();
	}
}
