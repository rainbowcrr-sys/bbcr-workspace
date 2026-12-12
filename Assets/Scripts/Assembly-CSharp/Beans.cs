using System.Collections;
using UnityEngine;

public class Beans : NPC
{
	[SerializeField]
	private Gum gumPre;

	public Gum gum;

	private PlayerManager targetedPlayer;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject[] audSkipSounds = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audTargetSounds = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audSpitSounds = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audPlayerHitSounds = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audNPCHitSounds = new SoundObject[0];

	[SerializeField]
	private SoundObject audSpit;

	[SerializeField]
	private Collider trigger;

	[SerializeField]
	private float cooldownTime = 15f;

	[SerializeField]
	private float normSpeed = 5f;

	[SerializeField]
	private float sprintSpeed = 25f;

	[SerializeField]
	private float minSprint = 0.25f;

	[SerializeField]
	private float maxSprint = 2f;

	[SerializeField]
	private float minSprintWait = 2f;

	[SerializeField]
	private float maxSprintWait = 10f;

	[SerializeField]
	private float sprintAudChance = 0.25f;

	private float cooldown;

	private float speed;

	private float sprintTime;

	private float sprintWait;

	private bool targeting;

	private bool spitting;

	private bool sprinting;

	private void Start()
	{
		speed = navigator.maxSpeed;
		sprintWait = Random.Range(minSprintWait, maxSprintWait);
		gum = Object.Instantiate(gumPre);
		gum.ec = ec;
		gum.beans = this;
		gum.Hide();
		Physics.IgnoreCollision(trigger, gum.Collider);
	}

	private void Update()
	{
		if (!controlOverride && !navigator.HasDestination)
		{
			Wander();
		}
		if (spitting || !(navigator.Speed > 0f))
		{
			return;
		}
		if (!sprinting)
		{
			sprintWait -= Time.deltaTime * ec.NpcTimeScale;
			if (sprintWait <= 0f)
			{
				sprinting = true;
				animator.SetBool("sprinting", value: true);
				navigator.SetSpeed(sprintSpeed);
				navigator.maxSpeed = sprintSpeed;
				sprintTime = Random.Range(minSprint, maxSprint);
				animator.Play("Beans_Sprint", -1, 0f);
				if (!audMan.IsPlaying && Random.value <= sprintAudChance)
				{
					audMan.QueueAudio(audSkipSounds[Random.Range(0, audSkipSounds.Length)]);
				}
			}
		}
		else
		{
			sprintTime -= Time.deltaTime * ec.NpcTimeScale;
			if (sprintTime <= 0f)
			{
				sprinting = false;
				animator.SetBool("sprinting", value: false);
				navigator.SetSpeed(normSpeed);
				navigator.maxSpeed = normSpeed;
				sprintWait = Random.Range(minSprintWait, maxSprintWait);
				animator.Play("Beans_Idle", -1, 0f);
			}
		}
	}

	public override void DestinationEmpty()
	{
		if (!controlOverride)
		{
			Wander();
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		if (!targeting && !player.Tagged && gum.Hidden)
		{
			targeting = true;
			targetedPlayer = player;
			if (cooldown <= 0f)
			{
				audMan.FlushQueue(endCurrent: true);
				audMan.QueueAudio(audTargetSounds[Random.Range(0, audTargetSounds.Length)]);
			}
		}
	}

	public override void PlayerLost(PlayerManager player)
	{
		if (targeting && targetedPlayer == player && !spitting)
		{
			targeting = false;
			targetedPlayer = null;
		}
	}

	private void Wander()
	{
		if (targeting && cooldown <= 0f)
		{
			StartCoroutine(SpitSequence());
		}
		else
		{
			WanderRandom();
		}
	}

	private void Spit()
	{
		gum.Reset();
		gum.transform.rotation = Directions.DirFromVector3(targetedPlayer.transform.position - base.transform.position, 45f).ToRotation();
		gum.transform.position = base.transform.position + gum.transform.forward * 4f;
		targeting = false;
		targetedPlayer = null;
		spitting = false;
		animator.Play("Beans_Spit", -1, 0f);
		audMan.PlaySingle(audSpit);
		audMan.QueueAudio(audSpitSounds[Random.Range(0, audSpitSounds.Length)]);
	}

	private IEnumerator SpitSequence()
	{
		cooldown = cooldownTime;
		spitting = true;
		float pause = 3f;
		navigator.SetSpeed(0f);
		navigator.maxSpeed = 0f;
		animator.Play("Beans_Chew", -1, 0f);
		while (pause > 0f)
		{
			pause -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		navigator.SetSpeed(speed);
		if (targetedPlayer != null)
		{
			Spit();
			while (cooldown > 0f)
			{
				cooldown -= Time.deltaTime * ec.EnvironmentTimeScale;
				yield return null;
			}
		}
		else
		{
			targeting = false;
			spitting = false;
			cooldown = 0f;
		}
	}

	public void PlayPlayer()
	{
		audMan.QueueAudio(audPlayerHitSounds[Random.Range(0, audPlayerHitSounds.Length)]);
	}

	public void PlayNPC()
	{
		audMan.QueueAudio(audNPCHitSounds[Random.Range(0, audNPCHitSounds.Length)]);
	}
}
