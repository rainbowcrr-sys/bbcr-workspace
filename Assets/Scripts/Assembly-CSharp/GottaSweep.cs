using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GottaSweep : NPC
{
	public Vector3 home;

	[SerializeField]
	private MovementModifier moveMod;

	private List<ActivityModifier> actMods = new List<ActivityModifier>();

	[SerializeField]
	private float minDelay = 60f;

	[SerializeField]
	private float maxDelay = 180f;

	[SerializeField]
	private float minActive = 30f;

	[SerializeField]
	private float maxActive = 60f;

	[SerializeField]
	private float speed = 40f;

	[SerializeField]
	private float moveModMultiplier = 0.9f;

	private float delayTime;

	private float activeTime;

	private float playerRideTime;

	private bool active;

	private bool timerActive;

	private bool playerRiding;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audIntro;

	[SerializeField]
	private SoundObject audSweep;

	private void Start()
	{
		home = base.transform.position;
		StartCoroutine(DelayTimer());
		if (Singleton<CoreGameManager>.Instance.hardMode)
		{
			moveModMultiplier = 1f;
		}
	}

	private void Update()
	{
		moveMod.movementAddend = navigator.Velocity / Time.deltaTime * moveModMultiplier;
		moveMod.forceTrigger = active;
		if (!navigator.HasDestination && !timerActive && !controlOverride)
		{
			StartCoroutine(DelayTimer());
		}
		if (playerRiding && active)
		{
			playerRideTime += Time.deltaTime;
			if (playerRideTime >= 30f)
			{
				Singleton<AchievementManager>.Instance.Set(Achievement.gottaSweep, status: true);
			}
		}
		else
		{
			playerRideTime = 0f;
		}
	}

	public override void DestinationEmpty()
	{
		base.DestinationEmpty();
		if (!controlOverride)
		{
			if (active)
			{
				WanderRandom();
			}
			else if (!timerActive)
			{
				StartCoroutine(DelayTimer());
			}
		}
	}

	private IEnumerator DelayTimer()
	{
		timerActive = true;
		delayTime = Random.Range(minDelay, maxDelay);
		while (delayTime > 0f)
		{
			if (!controlOverride)
			{
				delayTime -= Time.deltaTime * ec.NpcTimeScale;
			}
			yield return null;
		}
		active = true;
		navigator.SetSpeed(speed);
		WanderRandom();
		audMan.PlaySingle(audIntro);
		StartCoroutine(ActiveTimer());
		timerActive = false;
	}

	private IEnumerator ActiveTimer()
	{
		activeTime = Random.Range(minActive, maxActive);
		while (activeTime > 0f)
		{
			if (!controlOverride)
			{
				activeTime -= Time.deltaTime * ec.NpcTimeScale;
			}
			yield return null;
		}
		active = false;
		TargetPosition(home);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" || (other.tag == "NPC" && other.isTrigger))
		{
			audMan.PlaySingle(audSweep);
			ActivityModifier component = other.GetComponent<ActivityModifier>();
			if (!component.moveMods.Contains(moveMod))
			{
				component.moveMods.Add(moveMod);
				actMods.Add(component);
			}
			if (other.CompareTag("Player"))
			{
				playerRiding = true;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" || (other.tag == "NPC" && other.isTrigger))
		{
			ActivityModifier component = other.GetComponent<ActivityModifier>();
			component.moveMods.Remove(moveMod);
			actMods.Remove(component);
			if (other.CompareTag("Player"))
			{
				playerRiding = false;
			}
		}
	}

	public override void Despawn()
	{
		foreach (ActivityModifier actMod in actMods)
		{
			actMod.moveMods.Remove(moveMod);
		}
		base.Despawn();
	}
}
