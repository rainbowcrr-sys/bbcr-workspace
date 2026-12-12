using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPrize : NPC, IItemAcceptor
{
	private List<ActivityModifier> actMods = new List<ActivityModifier>();

	private MoveModsManager moveModsMan = new MoveModsManager();

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private AudioSource motorSource;

	[SerializeField]
	private SoundObject[] audHug = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audSee = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audLose = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audRand = new SoundObject[0];

	[SerializeField]
	private SoundObject audBang;

	private PlayerManager currentPlayer;

	private RaycastHit raycastHit;

	private Vector3 _rotation;

	private Vector3 _nextPoint;

	private Vector3 nextTarget;

	private IntVector2 standardTargetPos;

	private IntVector2 windowTargetPos;

	private IntVector2 currentStandardTargetPos;

	private IntVector2 currentWindowTargetPos;

	private TileController _currentTile;

	private float _xRangeMin;

	private float _xRangeMax;

	private float _zRangeMin;

	private float _zRangeMax;

	private float previousFrameSpeed;

	private Vector3 _position;

	[SerializeField]
	private float angleRange = 5f;

	[SerializeField]
	private float wanderSpeed = 10f;

	[SerializeField]
	private float chaseSpeed = 100f;

	[SerializeField]
	private float turnSpeed = 22.5f;

	[SerializeField]
	private float minPushSpeed = 10f;

	[SerializeField]
	private float randomAudioChance = 1f;

	[SerializeField]
	private float cutTime = 30f;

	[SerializeField]
	private float slamSpeed = 50f;

	private float cutTimeLeft;

	public float unseenDelay;

	public float _angleDiff;

	[Range(0f, 127f)]
	public int slamNoiseValue = 64;

	private bool pushing;

	private bool wiresCut;

	private bool atSlamSpeed;

	private bool targetingWindow;

	private bool hugEnabled;

	public bool playerInSight;

	private void Update()
	{
		playerInSight = unseenDelay > 0f;
		if (nextTarget != Vector3.zero)
		{
			TargetPosition(nextTarget);
		}
		if (!controlOverride && !navigator.HasDestination && navigator.Speed <= wanderSpeed + 1f)
		{
			WanderRandom();
		}
		if (navigator.NextPoint != base.transform.position)
		{
			_angleDiff = Mathf.DeltaAngle(base.transform.eulerAngles.y, Mathf.Atan2(navigator.NextPoint.x - base.transform.position.x, navigator.NextPoint.z - base.transform.position.z) * 57.29578f);
		}
		else
		{
			_angleDiff = 0f;
		}
		if (Mathf.Abs(_angleDiff) > angleRange || wiresCut)
		{
			navigator.maxSpeed = 0f;
			navigator.SetSpeed(0f);
			pushing = false;
		}
		else if (unseenDelay > 0f && (nextTarget == Vector3.zero || IntVector2.GetGridPosition(nextTarget) == IntVector2.GetGridPosition(navigator.CurrentDestination)))
		{
			pushing = true;
			navigator.maxSpeed = chaseSpeed;
		}
		else
		{
			pushing = false;
			navigator.maxSpeed = wanderSpeed;
		}
		if (wiresCut)
		{
			_rotation = base.transform.eulerAngles;
			_rotation.y += turnSpeed * 10f * Time.deltaTime * ec.NpcTimeScale;
			base.transform.eulerAngles = _rotation;
		}
		else if (navigator.Speed < minPushSpeed || Mathf.Abs(_angleDiff) <= angleRange)
		{
			_rotation = base.transform.eulerAngles;
			_rotation.y += Mathf.Min(turnSpeed * Time.deltaTime * ec.NpcTimeScale, Mathf.Abs(_angleDiff)) * Mathf.Sign(_angleDiff);
			base.transform.eulerAngles = _rotation;
		}
		UpdateMoveModStatus();
		if (!looker.PlayerInSight && unseenDelay > 0f)
		{
			unseenDelay -= Time.deltaTime * ec.NpcTimeScale;
			if (unseenDelay <= 0f)
			{
				LostPlayer();
			}
		}
		if (navigator.speed >= slamSpeed)
		{
			if (!atSlamSpeed)
			{
				navigator.passableObstacles.Add(PassableObstacle.Window);
				atSlamSpeed = true;
			}
			if (Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit, 5f, 2097152, QueryTriggerInteraction.Collide) && raycastHit.transform.CompareTag("Window"))
			{
				raycastHit.transform.GetComponent<Window>().Break(makeNoise: true);
			}
		}
		else if (atSlamSpeed)
		{
			navigator.passableObstacles.Remove(PassableObstacle.Window);
			atSlamSpeed = false;
		}
		if (navigator.speed == 0f && previousFrameSpeed >= slamSpeed && !wiresCut)
		{
			audMan.PlaySingle(audBang);
			ec.MakeNoise(base.transform.position, slamNoiseValue);
		}
		previousFrameSpeed = navigator.Speed;
		motorSource.pitch = 1f + navigator.speed / 50f;
	}

	private void UpdateMoveModStatus()
	{
		if (pushing && navigator.Velocity.magnitude / Time.deltaTime >= minPushSpeed && !wiresCut)
		{
			hugEnabled = true;
			UpdateMoveMods();
			return;
		}
		hugEnabled = false;
		for (int i = 0; i < moveModsMan.Count; i++)
		{
			moveModsMan.moveMod(i).movementAddend = Vector3.zero;
			moveModsMan.moveMod(i).movementMultiplier = 1f;
			moveModsMan.moveMod(i).forceTrigger = false;
		}
	}

	private void UpdateMoveMods()
	{
		Vector3 vector = base.transform.position + base.transform.forward * 2f;
		for (int i = 0; i < moveModsMan.Count; i++)
		{
			float f = Mathf.Abs((vector - moveModsMan.trans(i).position).magnitude);
			Vector3 vector2 = (vector - moveModsMan.trans(i).position).normalized * 2f * Mathf.Pow(f, 2f);
			Vector3 vector3 = base.transform.forward * (navigator.Speed + navigator.Acceleration);
			moveModsMan.moveMod(i).movementAddend = vector2 + vector3;
			moveModsMan.moveMod(i).movementMultiplier = 0.1f;
			moveModsMan.moveMod(i).forceTrigger = true;
		}
	}

	public override void TargetPosition(Vector3 target)
	{
		if (navigator.Speed > wanderSpeed + 1f)
		{
			nextTarget = target;
			return;
		}
		base.Navigator.FindPath(base.transform.position, target);
		base.Navigator.SkipCurrentDestinationPoint();
		nextTarget = Vector3.zero;
	}

	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		CutWires();
	}

	public bool ItemFits(Items item)
	{
		return item == Items.Scissors;
	}

	public void CutWires()
	{
		cutTimeLeft += cutTime;
		if (!wiresCut)
		{
			wiresCut = true;
			StartCoroutine(WireTimer());
		}
	}

	private IEnumerator WireTimer()
	{
		while (cutTimeLeft > 0f)
		{
			cutTimeLeft -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		wiresCut = false;
	}

	public override void DestinationEmpty()
	{
		if (!navigator.Wandering)
		{
			navigator.maxSpeed = 0f;
			navigator.SetSpeed(0f);
			pushing = false;
		}
		base.DestinationEmpty();
		if (controlOverride)
		{
			return;
		}
		currentStandardTargetPos.x = 0;
		currentStandardTargetPos.z = 0;
		currentWindowTargetPos.x = 0;
		currentWindowTargetPos.z = 0;
		if (navigator.Speed <= wanderSpeed + 1f)
		{
			WanderRandom();
			if (UnityEngine.Random.value * 100f <= randomAudioChance && !audMan.IsPlaying)
			{
				audMan.QueueAudio(audRand[UnityEngine.Random.Range(0, audRand.Length)]);
			}
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		aggroed = true;
		if (!controlOverride)
		{
			ChargeTarget(player.transform.position, forceCurrent: false);
			unseenDelay = 1f;
		}
	}

	public void ChargeTarget(Vector3 pos, bool forceCurrent)
	{
		Direction dir = Directions.DirFromVector3(pos - base.transform.position, 45f);
		standardTargetPos = IntVector2.GetGridPosition(pos);
		windowTargetPos = IntVector2.GetGridPosition(pos);
		ec.FurthestTileInDir(IntVector2.GetGridPosition(base.transform.position), dir, out standardTargetPos);
		ec.TempOpenWindows();
		ec.FurthestTileInDir(IntVector2.GetGridPosition(base.transform.position), dir, out windowTargetPos);
		ec.TempCloseWindows();
		if (forceCurrent)
		{
			currentStandardTargetPos = standardTargetPos;
			currentWindowTargetPos = windowTargetPos;
		}
		if (currentStandardTargetPos != standardTargetPos && currentWindowTargetPos != windowTargetPos)
		{
			TargetPosition(ec.TileFromPos(standardTargetPos).transform.position);
			targetingWindow = false;
			if (navigator.Speed <= wanderSpeed + 1f)
			{
				currentStandardTargetPos = standardTargetPos;
				currentWindowTargetPos = windowTargetPos;
			}
		}
		else if (atSlamSpeed)
		{
			if (!targetingWindow)
			{
				base.TargetPosition(ec.TileFromPos(currentWindowTargetPos).transform.position);
				targetingWindow = true;
			}
		}
		else if (targetingWindow)
		{
			base.TargetPosition(ec.TileFromPos(currentStandardTargetPos).transform.position);
			targetingWindow = false;
		}
	}

	private void LostPlayer()
	{
		aggroed = false;
		currentStandardTargetPos.x = 0;
		currentStandardTargetPos.z = 0;
		currentWindowTargetPos.x = 0;
		currentWindowTargetPos.z = 0;
		if (navigator.speed <= wanderSpeed + 1f)
		{
			WanderRandom();
		}
		navigator.maxSpeed = wanderSpeed;
		if (!audMan.IsPlaying)
		{
			audMan.QueueAudio(audLose[UnityEngine.Random.Range(0, audLose.Length)]);
		}
	}

	public override void PlayerSighted(PlayerManager player)
	{
		if (!audMan.IsPlaying)
		{
			audMan.QueueAudio(audSee[UnityEngine.Random.Range(0, audSee.Length)]);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			moveModsMan.AddMoveMod(other.transform);
			currentPlayer = other.GetComponent<PlayerManager>();
			PlayerManager playerManager = currentPlayer;
			playerManager.onPlayerTeleport = (PlayerManager.PlayerTeleportedFunction)Delegate.Combine(playerManager.onPlayerTeleport, new PlayerManager.PlayerTeleportedFunction(PlayerTeleported));
			if (hugEnabled)
			{
				other.transform.position = base.transform.position + base.transform.forward * 2f;
			}
			if (!audMan.IsPlaying)
			{
				audMan.QueueAudio(audHug[UnityEngine.Random.Range(0, audHug.Length)]);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			PlayerExitedTrigger(other.transform);
		}
	}

	private void PlayerExitedTrigger(Transform playerTrans)
	{
		moveModsMan.Remove(playerTrans);
		if (currentPlayer != null)
		{
			PlayerManager playerManager = currentPlayer;
			playerManager.onPlayerTeleport = (PlayerManager.PlayerTeleportedFunction)Delegate.Remove(playerManager.onPlayerTeleport, new PlayerManager.PlayerTeleportedFunction(PlayerTeleported));
			currentPlayer = null;
		}
	}

	public void PlayerTeleported(PlayerManager player, Vector3 pos, Vector3 positionDelta)
	{
		pushing = false;
		UpdateMoveModStatus();
		PlayerExitedTrigger(player.transform);
	}

	public override void Despawn()
	{
		if (currentPlayer != null)
		{
			PlayerManager playerManager = currentPlayer;
			playerManager.onPlayerTeleport = (PlayerManager.PlayerTeleportedFunction)Delegate.Combine(playerManager.onPlayerTeleport, new PlayerManager.PlayerTeleportedFunction(PlayerTeleported));
		}
		moveModsMan.RemoveAll();
		base.Despawn();
	}
}
