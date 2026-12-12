using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChalkFace : NPC
{
	[SerializeField]
	private Chalkboard chalkboardPre;

	[SerializeField]
	private List<TileShape> tileShapes = new List<TileShape>();

	private List<TileController> _potentialSpawns = new List<TileController>();

	[SerializeField]
	private SpriteRenderer chalkRenderer;

	[SerializeField]
	private SpriteRenderer flyingRenderer;

	private Color spriteColor = Color.white;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audLaugh;

	[SerializeField]
	private SoundObject audSpawn;

	[SerializeField]
	private float setTime = 15f;

	[SerializeField]
	private float lockTime = 15f;

	[SerializeField]
	private float spawnPercent = 50f;

	[SerializeField]
	private float spinSpeed = 90f;

	[SerializeField]
	private float approachSpeed = 10f;

	[SerializeField]
	private float acceleration = 10f;

	[SerializeField]
	[Range(0f, 127f)]
	private int noiseVal = 63;

	private int roomsToSpawn;

	private void Start()
	{
		List<RoomController> list = new List<RoomController>();
		foreach (RoomController room in ec.rooms)
		{
			if (room.category == RoomCategory.Class)
			{
				list.Add(room);
			}
		}
		roomsToSpawn = Mathf.RoundToInt((float)list.Count * (spawnPercent / 100f));
		for (int i = 0; i < roomsToSpawn; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			int index = Random.Range(0, list.Count);
			SpawnBoard(list[index]);
			list.RemoveAt(index);
		}
	}

	private void SpawnBoard(RoomController room)
	{
		_potentialSpawns = room.GetTilesOfShape(tileShapes, includeOpen: true);
		TileController tileController = null;
		bool flag = false;
		while (!flag && _potentialSpawns.Count > 0)
		{
			tileController = _potentialSpawns[Random.Range(0, _potentialSpawns.Count)];
			if (tileController.HasFreeWall)
			{
				Object.Instantiate(chalkboardPre, tileController.transform).Spawn(tileController, this);
				flag = true;
			}
			else
			{
				_potentialSpawns.Remove(tileController);
			}
		}
	}

	public void Teleport(Vector3 position, Quaternion rotation, RoomController room)
	{
		base.transform.position = position;
		base.transform.rotation = rotation;
		chalkRenderer.gameObject.SetActive(value: true);
		flyingRenderer.gameObject.SetActive(value: false);
		audMan.FlushQueue(endCurrent: true);
		StopAllCoroutines();
		StartCoroutine(Timer(setTime, room));
	}

	public void Cancel()
	{
		chalkRenderer.gameObject.SetActive(value: false);
		flyingRenderer.gameObject.SetActive(value: false);
		audMan.FlushQueue(endCurrent: true);
		StopAllCoroutines();
		chalkRenderer.color = Color.clear;
	}

	private IEnumerator Timer(float time, RoomController room)
	{
		bool soundStarted = false;
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			spriteColor.a = (time - setTime) / setTime * -1f;
			chalkRenderer.color = spriteColor;
			if (time <= 15f && !soundStarted)
			{
				soundStarted = true;
				audMan.PlaySingle(audSpawn);
			}
			yield return null;
		}
		chalkRenderer.gameObject.SetActive(value: false);
		flyingRenderer.gameObject.SetActive(value: true);
		foreach (Door door in room.doors)
		{
			door.LockTimed(lockTime);
		}
		ec.MakeNoise(base.transform.position, noiseVal);
		time = lockTime;
		audMan.QueueAudio(audLaugh);
		audMan.SetLoop(val: true);
		while (time > 0f)
		{
			base.transform.RotateAround(ec.RealRoomMid(room), Vector3.up, Time.deltaTime * spinSpeed * ec.NpcTimeScale);
			base.transform.position += (ec.RealRoomMid(room) + Vector3.up * 5f - base.transform.position).normalized * approachSpeed * Time.deltaTime * ec.NpcTimeScale;
			time -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		time = 5f;
		float accel = 0f;
		while (base.transform.position.y < (ec.RealRoomMid(room) + Vector3.up * 15f).y)
		{
			accel += acceleration * Time.deltaTime;
			base.transform.RotateAround(ec.RealRoomMid(room), Vector3.up, Time.deltaTime * (spinSpeed + accel) * ec.NpcTimeScale);
			base.transform.position += (ec.RealRoomMid(room) + Vector3.up * 15f - base.transform.position).normalized * approachSpeed * Time.deltaTime * ec.NpcTimeScale;
			time -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		audMan.FlushQueue(endCurrent: true);
	}
}
