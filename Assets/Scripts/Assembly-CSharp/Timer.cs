using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
	private float time;

	public float startTime;

	public bool beginOnStart;

	public bool ignoreTimeScale;

	public UnityEvent OnExpired;

	private void Start()
	{
		if (beginOnStart)
		{
			StartTimer(startTime);
		}
	}

	public void StartTimer(float time)
	{
		this.time = time;
		StopAllCoroutines();
		StartCoroutine(TimerRunner());
	}

	private IEnumerator TimerRunner()
	{
		while (time > 0f)
		{
			if (!ignoreTimeScale)
			{
				time -= Time.deltaTime;
			}
			else
			{
				time -= Time.unscaledDeltaTime;
			}
			yield return null;
		}
		OnExpired.Invoke();
	}
}
