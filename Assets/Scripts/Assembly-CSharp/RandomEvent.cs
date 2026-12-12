using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomEvent : MonoBehaviour
{
	protected IEnumerator eventTimer;

	[SerializeField]
	protected RandomEventType eventType = RandomEventType.Fog;

	[SerializeField]
	protected EnvironmentController ec;

	[SerializeField]
	protected System.Random crng = new System.Random();

	[SerializeField]
	private string eventDescKey = "Event_Fog";

	[SerializeField]
	protected SoundObject eventIntro;

	[SerializeField]
	private float eventTime;

	[SerializeField]
	protected float minEventTime = 30f;

	[SerializeField]
	protected float maxEventTime = 60f;

	[SerializeField]
	protected float descriptionTime = 5f;

	protected float remainingTime;

	protected bool active;

	public float EventTime => eventTime;

	public bool Active => active;

	public RandomEventType Type => eventType;

	public virtual void Initialize(EnvironmentController controller, System.Random rng)
	{
		ec = controller;
		crng = new System.Random(rng.Next());
	}

	public virtual void ClaimARoom(List<WeightedRoomController> weightedRooms)
	{
	}

	public virtual void AfterUpdateSetup()
	{
	}

	public virtual void PremadeSetup()
	{
	}

	public virtual void Begin()
	{
		active = true;
		eventTimer = Timer(eventTime);
		StartCoroutine(eventTimer);
		Singleton<CoreGameManager>.Instance.GetHud(0).ShowEventText(Singleton<LocalizationManager>.Instance.GetLocalizedText(eventDescKey), 5f);
	}

	public virtual void End()
	{
		active = false;
		ec.EventOver(this);
	}

	public virtual void ResetConditions()
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Unpause()
	{
	}

	public void SetEventTime(System.Random rng)
	{
		eventTime = (float)rng.NextDouble() * (maxEventTime - minEventTime) + minEventTime;
	}

	private IEnumerator Timer(float time)
	{
		remainingTime = time;
		while (remainingTime > 0f)
		{
			remainingTime -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		End();
	}
}
