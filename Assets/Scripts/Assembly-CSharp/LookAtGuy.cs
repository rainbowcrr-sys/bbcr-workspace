using System.Collections;
using UnityEngine;

public class LookAtGuy : NPC
{
	[SerializeField]
	private float moveSpeed;

	[SerializeField]
	private SpriteRenderer sprite;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private AudioManager blindAudMan;

	[SerializeField]
	private AudioManager rumbleAudMan;

	[SerializeField]
	private SoundObject audActivate;

	[SerializeField]
	private SoundObject audSighted;

	[SerializeField]
	private SoundObject audLoop;

	[SerializeField]
	private SoundObject audBlindStart;

	[SerializeField]
	private SoundObject audBlindLoop;

	public TimeScaleModifier timeScale = new TimeScaleModifier();

	public Fog fog;

	[SerializeField]
	private float[] speedLevels = new float[8];

	[SerializeField]
	private float fogTime = 120f;

	private float oldScale;

	private int ogLayer;

	private int currentSpeedLevel;

	private bool active;

	private bool activating;

	private bool freezing;

	private bool blinding;

	private bool moving;

	private void Update()
	{
		if (active)
		{
			if (looker.PlayerInSight && !looker.IsVisible)
			{
				if (currentSpeedLevel >= speedLevels.Length)
				{
					base.transform.position = players[0].transform.position;
					moveSpeed = 100000000f;
				}
				else
				{
					navigator.SetSpeed(speedLevels[currentSpeedLevel]);
					moveSpeed = speedLevels[currentSpeedLevel];
				}
				FreezeNPCs(freeze: false);
				moving = true;
			}
			else
			{
				if (moving)
				{
					currentSpeedLevel++;
				}
				navigator.maxSpeed = 0f;
				moving = false;
			}
		}
		else
		{
			navigator.maxSpeed = 0f;
			if (!blinding && looker.PlayerInSight && looker.IsVisible)
			{
				Activate();
			}
		}
	}

	private void Activate()
	{
		if (!activating)
		{
			activating = true;
			animator.Play("Rise", -1, 0f);
			rumbleAudMan.PlaySingle(audActivate);
			audMan.PlaySingle(audLoop);
			ec.FlickerLights(val: true);
			StartCoroutine(ActivateDelay());
		}
	}

	private IEnumerator ActivateDelay()
	{
		float time = 5f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		ec.FlickerLights(val: false);
		activating = false;
		active = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!blinding && active && other.CompareTag("Player"))
		{
			ec.AddFog(fog);
			blinding = true;
			active = false;
			sprite.enabled = false;
			ogLayer = base.gameObject.layer;
			base.gameObject.layer = 20;
			animator.Play("Reset", -1, 0f);
			blindAudMan.QueueAudio(audBlindStart);
			blindAudMan.QueueAudio(audBlindLoop);
			blindAudMan.SetLoop(val: true);
			StartCoroutine(FogTimer(fogTime));
		}
	}

	private IEnumerator FogTimer(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			if (ec.Active && !blindAudMan.IsPlaying)
			{
				blindAudMan.QueueAudio(audBlindStart);
				blindAudMan.QueueAudio(audBlindLoop);
				blindAudMan.SetLoop(val: true);
			}
			else if (!ec.Active && blindAudMan.IsPlaying)
			{
				blindAudMan.FlushQueue(endCurrent: true);
			}
			yield return null;
		}
		Respawn();
		ec.RemoveFog(fog);
		blinding = false;
		sprite.enabled = true;
		blindAudMan.FlushQueue(endCurrent: true);
		base.gameObject.layer = ogLayer;
	}

	public void Respawn()
	{
		base.transform.position = ec.mainHall.TileAtIndex(Random.Range(0, ec.mainHall.TileCount)).transform.position + Vector3.up * 5f;
		animator.Play("Reset", -1, 0f);
		currentSpeedLevel = 2;
	}

	private void FreezeNPCs(bool freeze)
	{
		if (freeze)
		{
			if (!freezing)
			{
				oldScale = ec.NpcTimeScale;
				ec.AddTimeScale(timeScale);
				freezing = true;
				audMan.SetLoop(val: true);
				audMan.maintainLoop = true;
				audMan.QueueAudio(audLoop);
				rumbleAudMan.PlaySingle(audSighted);
				ec.FlickerLights(val: true);
			}
		}
		else if (freezing)
		{
			ec.RemoveTimeScale(timeScale);
			freezing = false;
			audMan.FlushQueue(endCurrent: true);
			ec.FlickerLights(val: false);
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		TargetPlayer(player.transform.position);
		if (looker.IsVisible && active)
		{
			FreezeNPCs(freeze: true);
		}
	}

	public override void PlayerLost(PlayerManager player)
	{
		FreezeNPCs(freeze: false);
		ClearDetourState();
	}

	public override void DestinationEmpty()
	{
		base.DestinationEmpty();
	}
}
