using System.Collections;
using UnityEngine;

public class ITM_AlarmClock : Item, IClickable<int>
{
	private EnvironmentController ec;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audRing;

	[SerializeField]
	private SoundObject audWind;

	[SerializeField]
	private SpriteRenderer spriteRenderer;

	[SerializeField]
	private Sprite[] clockSprite = new Sprite[4];

	[SerializeField]
	private float[] setTime = new float[4] { 15f, 30f, 45f, 60f };

	private float time;

	[SerializeField]
	[Range(0f, 3f)]
	private int initSetTime = 1;

	[SerializeField]
	[Range(0f, 127f)]
	private int noiseVal = 112;

	private bool finished;

	public override bool Use(PlayerManager pm)
	{
		ec = pm.ec;
		base.transform.position = pm.transform.position;
		StartCoroutine(Timer(setTime[initSetTime]));
		return true;
	}

	private IEnumerator Timer(float initTime)
	{
		time = initTime;
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			if (time <= setTime[0])
			{
				spriteRenderer.sprite = clockSprite[0];
			}
			else if (time <= setTime[1])
			{
				spriteRenderer.sprite = clockSprite[1];
			}
			else if (time <= setTime[2])
			{
				spriteRenderer.sprite = clockSprite[2];
			}
			else
			{
				spriteRenderer.sprite = clockSprite[3];
			}
			yield return null;
		}
		ec.MakeNoise(base.transform.position, noiseVal);
		audMan.FlushQueue(endCurrent: true);
		audMan.PlaySingle(audRing);
		finished = true;
		spriteRenderer.sprite = clockSprite[3];
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}

	public void Clicked(int playerNumber)
	{
		if (!finished)
		{
			audMan.PlaySingle(audWind);
			if (time <= setTime[0])
			{
				time = setTime[1];
			}
			else if (time <= setTime[1])
			{
				time = setTime[2];
			}
			else if (time <= setTime[2])
			{
				time = setTime[3];
			}
			else
			{
				time = setTime[0];
			}
		}
	}
}
