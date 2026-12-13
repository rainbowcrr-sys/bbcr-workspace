using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NoLateTeacher : NPC
{
	private RoomController classRoom;

	private RoomController targetedRoom;

	private PlayerManager targetedPlayer;

	private List<RoomController> _potentialClassRooms = new List<RoomController>();

	private List<Door> _potentialDoors = new List<Door>();

	private Door targetedDoor;

	private Door _currentDoor;

	[SerializeField]
	private MovementModifier moveMod;

	[SerializeField]
	private TimeScaleModifier introModifier = new TimeScaleModifier();

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private AudioManager stompAudMan;

	[SerializeField]
	private SoundObject audIntro;

	[SerializeField]
	private SoundObject audInsructions;

	[SerializeField]
	private SoundObject audMinutes;

	[SerializeField]
	private SoundObject audMinutesLeft;

	[SerializeField]
	private SoundObject audTimesUp;

	[SerializeField]
	private SoundObject audInTime;

	[SerializeField]
	private SoundObject audStomp;

	[SerializeField]
	private SoundObject audScream;

	[SerializeField]
	private SoundObject audDismissed;

	[SerializeField]
	private SoundObject audSpot;

	[SerializeField]
	private SoundObject[] audNumbers = new SoundObject[10];

	[SerializeField]
	private NoLateIcon mapIconPre;

	private NoLateIcon mapIcon;

	[SerializeField]
	private TMP_Text popupText;

	[SerializeField]
	private Canvas popupCanvas;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private Animator popupAnimator;

	[SerializeField]
	private SpriteRenderer sprite;

	[SerializeField]
	private Sprite normalSprite;

	[SerializeField]
	private Sprite angrySprite;

	[SerializeField]
	private Collider trigger;

	private IntVector2 _playerPosition;

	[SerializeField]
	private float walkSpeed = 10f;

	[SerializeField]
	private float runSpeed = 30f;

	[SerializeField]
	private float angrySpeed = 75f;

	[SerializeField]
	private float classTime = 300f;

	[SerializeField]
	private float doorChance = 0.95f;

	[SerializeField]
	private float stompDistance = 5f;

	[SerializeField]
	private float dragSpeed = 50f;

	[SerializeField]
	private float dragMultiplier = 0.25f;

	[SerializeField]
	private float teachTime = 3f;

	[SerializeField]
	private float angryTeachTime = 15f;

	[SerializeField]
	private float attackDelay = 0.25f;

	[SerializeField]
	private float maxDragDistance = 50f;

	[SerializeField]
	private float minDragDistance = 2f;

	[SerializeField]
	private float dragBreakDistance = 10f;

	[SerializeField]
	private float resetDelay = 120f;

	private float toNextStomp;

	private float _playerDistance;

	[SerializeField]
	private int successPoints = 100;

	[SerializeField]
	[Range(0f, 127f)]
	private int noiseVal = 126;

	private bool activated;

	private bool angry;

	private bool approaching;

	private bool attacking;

	private bool teaching;

	private bool finished;

	private bool returningToPlayer;

	private bool dragBroken;

	private bool classReady;

	private bool _playerPathSuccess;

	private void Start()
	{
		toNextStomp = stompDistance;
		ReInit();
	}

	private void Update()
	{
		if (finished)
		{
			if (!navigator.HasDestination && !controlOverride)
			{
				WanderRandom();
				navigator.SetSpeed(walkSpeed);
				navigator.maxSpeed = walkSpeed;
			}
		}
		else if (!activated && !angry)
		{
			if (!navigator.HasDestination && !controlOverride)
			{
				WanderRandom();
				navigator.SetSpeed(walkSpeed);
				navigator.maxSpeed = walkSpeed;
			}
		}
		else if (activated && !angry && !teaching)
		{
			if (!navigator.HasDestination && !controlOverride)
			{
				TargetPosition(classRoom.TileAtIndex(Random.Range(0, classRoom.TileCount)).transform.position);
				navigator.SetSpeed(walkSpeed);
				navigator.maxSpeed = walkSpeed;
			}
			_playerPosition = IntVector2.GetGridPosition(targetedPlayer.transform.position);
			if (classReady && ec.TileFromPos(_playerPosition) != null && ec.TileFromPos(_playerPosition).room == classRoom)
			{
				StopAllCoroutines();
				StartCoroutine(TeachTimer(teachTime));
				teaching = true;
				Singleton<CoreGameManager>.Instance.AddPoints(successPoints, targetedPlayer.playerNumber, playAnimation: true);
				audMan.PlaySingle(audInTime);
			}
		}
		else if (angry && !attacking && !approaching)
		{
			_playerPosition = IntVector2.GetGridPosition(targetedPlayer.transform.position);
			if (ec.TileFromPos(_playerPosition) != null && ec.TileFromPos(_playerPosition).room.type == RoomType.Room && ec.TileFromPos(_playerPosition).room.doors.Count > 0)
			{
				if (ec.TileFromPos(_playerPosition).room != targetedRoom)
				{
					_potentialDoors.Clear();
					for (int i = 0; i < ec.TileFromPos(_playerPosition).room.doors.Count; i++)
					{
						if (ec.TileFromPos(_playerPosition).room.doors[i].bTile.room.type == RoomType.Hall)
						{
							_potentialDoors.Add(ec.TileFromPos(_playerPosition).room.doors[i]);
						}
					}
					if (_potentialDoors.Count > 0)
					{
						targetedRoom = ec.TileFromPos(_playerPosition).room;
						targetedDoor = targetedRoom.doors[Random.Range(0, _potentialDoors.Count)];
					}
					else
					{
						targetedRoom = null;
						targetedDoor = null;
					}
				}
			}
			else
			{
				targetedRoom = null;
				targetedDoor = null;
			}
			if (targetedDoor != null)
			{
				TargetPosition(targetedDoor.bTile.transform.position + Vector3.up * 5f);
			}
			if (targetedPlayer.pc.clickedThisFrame != null && targetedDoor != null && !targetedDoor.locked && targetedPlayer.pc.clickedThisFrame == targetedDoor.gameObject && !approaching)
			{
				Attack();
			}
		}
		else if (attacking && !teaching)
		{
			_playerPosition = IntVector2.GetGridPosition(targetedPlayer.transform.position);
			_playerDistance = Mathf.Abs((base.transform.position - targetedPlayer.transform.position).magnitude);
			if (_playerDistance > dragBreakDistance)
			{
				dragBroken = true;
			}
			if (!returningToPlayer)
			{
				if (_playerDistance < maxDragDistance)
				{
					if (!navigator.HasDestination)
					{
						returningToPlayer = true;
					}
				}
				else
				{
					returningToPlayer = true;
				}
			}
			else if (returningToPlayer)
			{
				if (_playerDistance > minDragDistance)
				{
					TargetPosition(targetedPlayer.transform.position);
				}
				else
				{
					returningToPlayer = false;
					dragBroken = false;
					TargetPosition(classRoom.TileAtIndex(Random.Range(0, classRoom.TileCount)).transform.position);
				}
			}
			if (!dragBroken)
			{
				moveMod.movementAddend = (base.transform.position - targetedPlayer.transform.position).normalized * (dragSpeed + _playerDistance);
				moveMod.movementMultiplier = dragMultiplier;
			}
			else
			{
				moveMod.movementAddend = Vector3.zero;
				moveMod.movementMultiplier = 1f;
			}
			if (ec.TileFromPos(_playerPosition) != null && ec.TileFromPos(_playerPosition).room == classRoom && !ec.TileFromPos(_playerPosition).doorHere)
			{
				teaching = true;
				moveMod.movementAddend = Vector3.zero;
				moveMod.movementMultiplier = 1f;
				foreach (Door door in classRoom.doors)
				{
					door.Shut();
					door.LockTimed(angryTeachTime);
				}
				StartCoroutine(TeachTimer(angryTeachTime));
				ec.MakeNoise(ec.RealRoomMid(classRoom), noiseVal);
			}
		}
		else if (teaching && !navigator.HasDestination)
		{
			TargetPosition(classRoom.TileAtIndex(Random.Range(0, classRoom.TileCount)).transform.position);
		}
		if (navigator.Velocity.magnitude / Time.deltaTime > 0.1f)
		{
			float num = navigator.Velocity.magnitude - toNextStomp;
			toNextStomp -= navigator.Velocity.magnitude;
			while (toNextStomp <= 0f)
			{
				toNextStomp = stompDistance - num;
				stompAudMan.PlaySingle(audStomp);
				animator.Play("Hop", -1, 0f);
			}
		}
	}

	private void Teleport()
	{
		base.transform.position = ec.RealRoomMid(classRoom);
		targetedPlayer.transform.position = ec.RealRoomMid(classRoom);
	}

	public override void PlayerSighted(PlayerManager player)
	{
		base.PlayerSighted(player);
		if (!activated && !player.Tagged)
		{
			audMan.PlaySingle(audSpot);
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		base.PlayerInSight(player);
		aggroed = true;
		if (!controlOverride && !activated && !player.Tagged)
		{
			TargetPlayer(player.transform.position);
			navigator.maxSpeed = runSpeed;
			navigator.SetSpeed(runSpeed);
		}
	}

	public override void PlayerLost(PlayerManager player)
	{
		base.PlayerLost(player);
		if (!activated)
		{
			aggroed = false;
		}
	}

	private void Attack()
	{
		approaching = true;
		sprite.gameObject.SetActive(value: true);
		trigger.enabled = true;
		targetedPlayer.Am.moveMods.Add(moveMod);
		sprite.sprite = angrySprite;
		audMan.PlaySingle(audScream);
		StartCoroutine(AttackDelay(attackDelay));
	}

	private void ReInit()
	{
		activated = false;
		angry = false;
		approaching = false;
		attacking = false;
		teaching = false;
		finished = false;
		returningToPlayer = false;
		classReady = false;
		StartCoroutine(ReTrigger());
		_potentialClassRooms.Clear();
		foreach (RoomController room in ec.rooms)
		{
			if (room.category == RoomCategory.Class)
			{
				_potentialClassRooms.Add(room);
			}
		}
		classRoom = _potentialClassRooms[Random.Range(0, _potentialClassRooms.Count)];
	}

	private IEnumerator AttackDelay(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		attacking = true;
		moveMod.movementMultiplier = 1f;
		ec.MakeNoise(ec.RealRoomMid(classRoom), noiseVal);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			if (!activated)
			{
				PlayerManager component = other.GetComponent<PlayerManager>();
				if (!component.Tagged)
				{
					activated = true;
					aggroed = true;
					component.plm.am.moveMods.Add(moveMod);
					moveMod.movementMultiplier = 0f;
					navigator.SetSpeed(0f);
					navigator.maxSpeed = 0f;
					targetedPlayer = component;
					TargetPosition(classRoom.TileAtIndex(Random.Range(0, classRoom.TileCount)).transform.position);
					ec.AddTimeScale(introModifier);
					for (int i = 0; i < classRoom.TileCount; i++)
					{
						ec.map.Find(classRoom.TileAtIndex(i).position.x, classRoom.TileAtIndex(i).position.z);
					}
					TileController tileController = ec.TileFromPos(IntVector2.GetGridPosition(ec.RealRoomMid(classRoom)));
					mapIcon = Object.Instantiate(mapIconPre, ec.map.tiles[tileController.position.x, tileController.position.z].transform);
					mapIcon.timeText.text = Mathf.Floor(classTime / 60f).ToString("0") + ":" + (classTime % 60f).ToString("00");
					popupCanvas.worldCamera = Singleton<CoreGameManager>.Instance.GetCamera(targetedPlayer.playerNumber).canvasCam;
					popupCanvas.transform.parent = null;
					popupCanvas.gameObject.SetActive(value: true);
					audMan.FlushQueue(endCurrent: true);
					audMan.QueueAudio(audIntro);
					audMan.QueueAudio(audNumbers[Mathf.RoundToInt(classTime / 60f)]);
					audMan.QueueAudio(audMinutes);
					audMan.QueueAudio(audInsructions);
					StartCoroutine(Intro(component));
				}
			}
			else
			{
				_ = angry;
			}
		}
		if (other.tag == "StandardDoor")
		{
			_currentDoor = other.GetComponent<Door>();
			if (_currentDoor.locked)
			{
				_currentDoor.Unlock();
				_currentDoor.OpenTimed(5f, makeNoise: false);
			}
		}
	}

	private IEnumerator Intro(PlayerManager player)
	{
		float time = 3f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		player.plm.am.moveMods.Remove(moveMod);
		ec.RemoveTimeScale(introModifier);
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		navigator.SetSpeed(runSpeed);
		classReady = true;
		StartCoroutine(Timer(classTime));
	}

	private IEnumerator Timer(float time)
	{
		int currentDisplayTime = 0;
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			if (Mathf.Floor(time) != (float)currentDisplayTime)
			{
				currentDisplayTime = (int)Mathf.Floor(time);
				mapIcon.timeText.text = Mathf.Floor(currentDisplayTime / 60).ToString("0") + ":" + (currentDisplayTime % 60).ToString("00");
				popupText.text = mapIcon.timeText.text;
				if (currentDisplayTime % 60 == 2)
				{
					popupAnimator.Play("TimerSlide", -1, 0f);
					Singleton<CoreGameManager>.Instance.audMan.QueueAudio(audNumbers[currentDisplayTime / 60]);
					Singleton<CoreGameManager>.Instance.audMan.QueueAudio(audMinutesLeft);
				}
			}
			yield return null;
		}
		angry = true;
		sprite.gameObject.SetActive(value: false);
		navigator.SetSpeed(angrySpeed);
		trigger.enabled = false;
		mapIcon.gameObject.SetActive(value: false);
		Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audTimesUp);
	}

	private IEnumerator TeachTimer(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		targetedPlayer.Am.moveMods.Remove(moveMod);
		navigator.SetSpeed(walkSpeed);
		navigator.maxSpeed = walkSpeed;
		angry = false;
		finished = true;
		aggroed = false;
		sprite.sprite = normalSprite;
		audMan.QueueAudio(audDismissed);
		mapIcon.gameObject.SetActive(value: false);
		StartCoroutine(ResetDelay(resetDelay));
	}

	private IEnumerator ResetDelay(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		ReInit();
	}

	private IEnumerator ReTrigger()
	{
		int layer = base.gameObject.layer;
		yield return null;
		base.gameObject.layer = 19;
		yield return null;
		base.gameObject.layer = layer;
	}

	private void OnDestroy()
	{
		if (targetedPlayer != null)
		{
			targetedPlayer.plm.am.moveMods.Remove(moveMod);
		}
		ec.RemoveTimeScale(introModifier);
	}
}
