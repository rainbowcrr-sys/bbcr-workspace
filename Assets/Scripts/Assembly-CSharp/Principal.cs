using System.Collections;
using UnityEngine;

public class Principal : NPC
{
	private PlayerManager targetedPlayer;

	private Transform targetedNPC;

	[SerializeField]
	private DetentionUi detentionUiPre;

	private DetentionUi detentionUi;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject[] audTimes = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audScolds = new SoundObject[0];

	[SerializeField]
	private SoundObject audNoRunning;

	[SerializeField]
	private SoundObject audNoDrinking;

	[SerializeField]
	private SoundObject audNoEating;

	[SerializeField]
	private SoundObject audNoFaculty;

	[SerializeField]
	private SoundObject audNoStabbing;

	[SerializeField]
	private SoundObject audNoBullying;

	[SerializeField]
	private SoundObject audNoEscaping;

	[SerializeField]
	private SoundObject audNoLockers;

	[SerializeField]
	private SoundObject audNoAfterHours;

	[SerializeField]
	private SoundObject audDetention;

	[SerializeField]
	private SoundObject audWhistle;

	[SerializeField]
	private SoundObject audComing;

	[SerializeField]
	private IEnumerator runTimer;

	[SerializeField]
	private float detentionInit = 15f;

	[SerializeField]
	private float detentionInc = 5f;

	[SerializeField]
	private float whistleChance = 2f;

	[SerializeField]
	private float whistleSpeed = 200f;

	private float defaultSpeed;

	private float[] timeInSight = new float[0];

	[SerializeField]
	[Range(0f, 127f)]
	private int detentionNoise = 95;

	private int detentionLevel;

	[SerializeField]
	private float timeToScold = 1f;

	[SerializeField]
	private bool allKnowing;

	private bool angry;

	private bool chasingWhistle;

	private void Start()
	{
		timeInSight = new float[players.Count];
		defaultSpeed = navigator.maxSpeed;
		if (Singleton<CoreGameManager>.Instance.hardMode)
		{
			allKnowing = true;
		}
	}

	private void Update()
	{
		if (controlOverride)
		{
			return;
		}
		if (angry)
		{
			if ((looker.PlayerInSight || allKnowing) && ec.CheckPath(ec.TileFromPos(IntVector2.GetGridPosition(base.transform.position)), ec.TileFromPos(IntVector2.GetGridPosition(targetedPlayer.transform.position)), PathType.Nav))
			{
				TargetPlayer(targetedPlayer.transform.position);
			}
		}
		else
		{
			foreach (NPC npc in ec.Npcs)
			{
				if (!npc.Disobeying)
				{
					continue;
				}
				looker.Raycast(npc.transform, Mathf.Min((base.transform.position - npc.transform.position).magnitude + npc.Navigator.Velocity.magnitude, looker.distance, npc.ec.MaxRaycast), out var targetSighted);
				if (targetSighted)
				{
					TargetPosition(npc.transform.position);
					if (npc.transform != targetedNPC)
					{
						Scold(npc.BrokenRule);
					}
					targetedNPC = npc.transform;
				}
				break;
			}
		}
		if (!navigator.HasDestination)
		{
			WanderRounds();
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (angry && other.tag == "Player" && other.GetComponent<PlayerManager>() == targetedPlayer && ec.offices.Count > 0)
		{
			SendToDetention();
		}
		if (other.transform == targetedNPC)
		{
			NPC component = other.GetComponent<NPC>();
			int index = Random.Range(0, ec.offices.Count);
			component.transform.position = ec.RealRoomMid(ec.offices[index]) + Vector3.up * 5f;
			component.ClearGuilt();
			targetedNPC = null;
			Singleton<AchievementManager>.Instance.Set(Achievement.bullyDetention, status: true);
		}
	}

	private void SendToDetention()
	{
		int index = Random.Range(0, ec.offices.Count);
		targetedPlayer.Teleport(ec.RealRoomMid(ec.offices[index]));
		targetedPlayer.ClearGuilt();
		base.transform.position = targetedPlayer.transform.position + targetedPlayer.transform.forward * 10f;
		float time = detentionInit + detentionInc * (float)detentionLevel;
		if (detentionLevel >= audTimes.Length - 1)
		{
			time = 99f;
		}
		foreach (Door door in ec.offices[index].doors)
		{
			door.LockTimed(time);
		}
		ec.offices[index].functionObject.AddComponent<DetentionManager>().Initialize(time, ec);
		audMan.QueueAudio(audTimes[detentionLevel]);
		audMan.QueueAudio(audDetention);
		audMan.QueueAudio(audScolds[Random.Range(0, audScolds.Length)]);
		navigator.maxSpeed = 0f;
		StartCoroutine(Wait(3f));
		angry = false;
		aggroed = false;
		timeInSight[targetedPlayer.playerNumber] = 0f;
		if (detentionUi != null)
		{
			Object.Destroy(detentionUi.gameObject);
		}
		detentionUi = Object.Instantiate(detentionUiPre);
		detentionUi.Initialize(Singleton<CoreGameManager>.Instance.GetCamera(targetedPlayer.playerNumber).canvasCam, time, ec);
		if (!Singleton<CoreGameManager>.Instance.hardMode)
		{
			detentionLevel = Mathf.Min(detentionLevel + 1, audTimes.Length - 1);
		}
		else
		{
			detentionLevel = Mathf.Min(detentionLevel + 3, audTimes.Length - 1);
		}
		ec.MakeNoise(targetedPlayer.transform.position, detentionNoise);
	}

	public override void DestinationEmpty()
	{
		base.DestinationEmpty();
		if (controlOverride || returningFromDetour)
		{
			return;
		}
		if (angry)
		{
			if ((looker.PlayerInSight || allKnowing) && ec.CheckPath(ec.TileFromPos(IntVector2.GetGridPosition(base.transform.position)), ec.TileFromPos(IntVector2.GetGridPosition(targetedPlayer.transform.position)), PathType.Nav))
			{
				TargetPlayer(targetedPlayer.transform.position);
			}
			return;
		}
		WanderRounds();
		if (Random.Range(0f, 100f) < whistleChance && !audMan.IsPlaying)
		{
			audMan.PlaySingle(audWhistle);
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		if (player.Disobeying && !angry && !player.Tagged)
		{
			timeInSight[player.playerNumber] += Time.deltaTime * ec.NpcTimeScale;
			if (timeInSight[player.playerNumber] >= timeToScold)
			{
				angry = true;
				aggroed = true;
				targetedPlayer = player;
				Scold(player.ruleBreak);
			}
		}
	}

	public override void PlayerLost(PlayerManager player)
	{
		timeInSight[player.playerNumber] = 0f;
	}

	private void Scold(string brokenRule)
	{
		audMan.FlushQueue(endCurrent: true);
		if (brokenRule != null)
		{
			switch (brokenRule)
			{
			case "Running":
				audMan.QueueAudio(audNoRunning);
				break;
			case "Faculty":
				audMan.QueueAudio(audNoFaculty);
				break;
			case "Drinking":
				audMan.QueueAudio(audNoDrinking);
				break;
			case "Escaping":
				audMan.QueueAudio(audNoEscaping);
				break;
			case "Lockers":
				audMan.QueueAudio(audNoLockers);
				break;
			case "AfterHours":
				audMan.QueueAudio(audNoAfterHours);
				break;
			case "Bullying":
				audMan.QueueAudio(audNoBullying);
				break;
			}
		}
	}

	public void WhistleReact(Vector3 target)
	{
		TargetPosition(target);
		navigator.SetSpeed(whistleSpeed);
		if (chasingWhistle)
		{
			StopCoroutine(runTimer);
		}
		runTimer = RunTimer(target);
		chasingWhistle = true;
		StartCoroutine(runTimer);
		audMan.FlushQueue(endCurrent: true);
		audMan.PlaySingle(audComing);
	}

	private IEnumerator RunTimer(Vector3 target)
	{
		yield return null;
		IntVector2 targetPos = IntVector2.GetGridPosition(target);
		while (IntVector2.GetGridPosition(navigator.CurrentDestination) == targetPos)
		{
			yield return null;
		}
		navigator.maxSpeed = defaultSpeed;
	}

	private IEnumerator Wait(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		chasingWhistle = false;
		navigator.SetSpeed(defaultSpeed);
	}
}
