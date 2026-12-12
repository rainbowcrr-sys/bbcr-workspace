using System.Collections;
using UnityEngine;

public class ClassicPartyWin : MonoBehaviour
{
	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject sound;

	[SerializeField]
	private RectTransform[] flames = new RectTransform[0];

	[SerializeField]
	private RectTransform[] flickers = new RectTransform[0];

	[SerializeField]
	private GameObject bg;

	[SerializeField]
	private GameObject blackScreen;

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void Initialize()
	{
		bg.SetActive(value: true);
		audMan.QueueAudio(sound);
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
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		int ticks = 0;
		int currentVal = 0;
		float totalTime = 0f;
		Vector3 vector = default;
		while (totalTime < 6f)
		{
			int num = Mathf.CeilToInt(Time.unscaledDeltaTime * 60f);
			ticks += num;
			totalTime += Time.unscaledDeltaTime;
			for (int i = 0; i < num; i++)
			{
				vector.x = Random.Range(-280, 280);
				vector.y = Random.Range(-180, 180);
				vector.z = 0f;
				flames[currentVal].localPosition = vector;
				flames[currentVal].gameObject.SetActive(value: true);
				currentVal++;
				if (currentVal >= flames.Length)
				{
					currentVal = 0;
				}
			}
			if (Random.Range(0, 4) == 0)
			{
				int num2 = Random.Range(0, flickers.Length);
				if (Random.Range(0, 2) == 0)
				{
					flickers[num2].gameObject.SetActive(!flickers[num2].gameObject.activeSelf);
				}
				else
				{
					vector.z = 1f;
					vector.x = Random.Range(1f, 5f);
					if (Random.Range(0, 2) == 0)
					{
						vector.x = 1f / vector.x;
					}
					if (Random.Range(0, 2) == 0)
					{
						vector.x *= -1f;
					}
					vector.y = Random.Range(1f, 5f);
					if (Random.Range(0, 2) == 0)
					{
						vector.y = 1f / vector.y;
					}
					if (Random.Range(0, 2) == 0)
					{
						vector.y *= -1f;
					}
					flickers[num2].localScale = vector;
				}
			}
			yield return null;
		}
		blackScreen.gameObject.SetActive(value: true);
		float time = 5f;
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
