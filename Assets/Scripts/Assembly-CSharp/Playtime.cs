using System.Collections;
using UnityEngine;

public class Playtime : NPC
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject[] audCount = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audCalls = new SoundObject[0];

	[SerializeField]
	private SoundObject audLetsPlay;

	[SerializeField]
	private SoundObject audGo;

	[SerializeField]
	private SoundObject audCongrats;

	[SerializeField]
	private SoundObject audOops;

	[SerializeField]
	private SoundObject audSad;

	[SerializeField]
	private Jumprope jumpropePre;

	private Jumprope currentJumprope;

	[SerializeField]
	private float normSpeed = 12f;

	[SerializeField]
	private float runSpeed = 20f;

	[SerializeField]
	private float initialCooldown = 15f;

	[SerializeField]
	private float calloutChance = 0.05f;

	private float cooldown;

	private float sadTime;

	private bool playing;

	private void Start()
	{
		navigator.maxSpeed = normSpeed;
		navigator.SetSpeed(normSpeed);
	}

	private void Update()
	{
		if (!controlOverride && !navigator.HasDestination && !playing)
		{
			WanderRandom();
			CalloutChance();
		}
	}

	public override void DestinationEmpty()
	{
		base.DestinationEmpty();
		if (!controlOverride && !returningFromDetour)
		{
			WanderRandom();
			CalloutChance();
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		if (cooldown <= 0f && !playing && !player.Tagged)
		{
			if (!controlOverride)
			{
				TargetPlayer(player.transform.position);
				navigator.maxSpeed = runSpeed;
				navigator.SetSpeed(runSpeed);
			}
			aggroed = true;
		}
		else if (aggroed && player.Tagged)
		{
			Directions.ReverseList(navigator.currentDirs);
			WanderRandom();
			navigator.maxSpeed = normSpeed;
			navigator.SetSpeed(normSpeed);
			navigator.ClearDestination();
			aggroed = false;
		}
	}

	public override void PlayerSighted(PlayerManager player)
	{
		if (cooldown <= 0f && !audMan.audioDevice.isPlaying && !player.Tagged)
		{
			audMan.PlaySingle(audLetsPlay);
		}
	}

	public override void PlayerLost(PlayerManager player)
	{
		if (!playing && cooldown <= 0f && !player.Tagged)
		{
			if (!controlOverride)
			{
				Directions.ReverseList(navigator.currentDirs);
				WanderRandom();
				navigator.maxSpeed = normSpeed;
				navigator.SetSpeed(normSpeed);
				navigator.ClearDestination();
			}
			aggroed = false;
		}
	}

	public void JumpropeHit()
	{
		audMan.PlaySingle(audOops);
	}

	public void Count(int jumps)
	{
		audMan.PlaySingle(audCount[jumps - 1]);
	}

	public void EndJumprope(bool won)
	{
		StartCoroutine(Cooldown(initialCooldown));
		playing = false;
		navigator.maxSpeed = normSpeed;
		navigator.SetSpeed(normSpeed);
		if (won)
		{
			audMan.PlaySingle(audCongrats);
		}
		else
		{
			audMan.FlushQueue(endCurrent: true);
			audMan.PlaySingle(audSad);
			animator.Play("PLAY_Sad", -1, 0f);
		}
		if (!controlOverride)
		{
			WanderRandom();
		}
	}

	private void CalloutChance()
	{
		if (Random.value <= calloutChance)
		{
			RandomCallout();
		}
	}

	private void RandomCallout()
	{
		int num = Random.Range(0, audCalls.Length);
		if (!audMan.audioDevice.isPlaying)
		{
			audMan.PlaySingle(audCalls[num]);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!playing && cooldown <= 0f && other.tag == "Player")
		{
			PlayerManager component = other.GetComponent<PlayerManager>();
			if (!component.Tagged)
			{
				currentJumprope = Object.Instantiate(jumpropePre);
				currentJumprope.player = component;
				currentJumprope.playtime = this;
				playing = true;
				navigator.maxSpeed = 0f;
				float radius = navigator.Cc.radius;
				navigator.Cc.radius = navigator.Radius;
				navigator.Cc.Move((base.transform.position - other.transform.position).normalized * 10f);
				navigator.Cc.radius = radius;
				audMan.PlaySingle(audGo);
				aggroed = false;
			}
		}
	}

	private IEnumerator Cooldown(float val)
	{
		cooldown = val;
		while (cooldown > 0f)
		{
			cooldown -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		animator.Play("PLAY_Jump", -1, 0f);
		cooldown = 0f;
	}
}
