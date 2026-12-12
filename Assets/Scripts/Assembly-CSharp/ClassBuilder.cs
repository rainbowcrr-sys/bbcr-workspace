using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassBuilder : RoomBuilder
{
	[SerializeField]
	private MeshRenderer chairPre;

	[SerializeField]
	private MeshRenderer deskPre;

	[SerializeField]
	private MeshRenderer teachDeskPre;

	[SerializeField]
	private Activity activityPre;

	[SerializeField]
	private int minPerfectness;

	[SerializeField]
	private int maxPerfectness = 100;

	[SerializeField]
	private float chairDistance = 0.2f;

	private float perfectness;

	[SerializeField]
	private Notebook notebookPre;

	private Direction dir;

	public override void Setup(LevelBuilder lg, RoomController room, System.Random rng)
	{
		base.Setup(lg, room, rng);
		perfectness = cRNG.Next(minPerfectness, maxPerfectness);
	}

	public override void Build()
	{
		base.Build();
		builder = Builder();
		StartCoroutine(builder);
	}

	private IEnumerator Builder()
	{
		List<Direction> list = Directions.All();
		if (room.size.x < 4)
		{
			list.Remove(Direction.East);
			list.Remove(Direction.West);
		}
		if (room.size.z < 4)
		{
			list.Remove(Direction.North);
			list.Remove(Direction.South);
		}
		if (list.Count > 0)
		{
			dir = list[cRNG.Next(0, list.Count)];
		}
		int num = 1;
		int xEnd = room.size.x - 1;
		int zStart = 1;
		int zEnd = room.size.z - 1;
		Vector2 deskPos = default;
		switch (dir)
		{
		case Direction.North:
			zEnd = room.size.z - 2;
			deskPos.y = room.size.z - 1;
			deskPos.x = (float)room.size.x / 2f;
			break;
		case Direction.East:
			xEnd = room.size.x - 2;
			deskPos.x = room.size.x - 1;
			deskPos.y = (float)room.size.z / 2f;
			break;
		case Direction.South:
			zStart = 2;
			deskPos.y = 1f;
			deskPos.x = (float)room.size.x / 2f;
			break;
		case Direction.West:
			num = 2;
			deskPos.x = 1f;
			deskPos.y = (float)room.size.z / 2f;
			break;
		}
		List<Transform> objectsSpawned = new List<Transform>();
		for (int x = num; x < xEnd; x++)
		{
			for (int z = zStart; z < zEnd; z++)
			{
				Vector3 vector = new Vector3(0.5f, 0f, 0.5f);
				MeshRenderer meshRenderer = PlaceObject(deskPre, new Vector3(x, 0f, z) + vector, dir.ToRotation());
				PlaceObject(chairPre, new Vector3(x, 0f, z) + vector + meshRenderer.transform.forward * (0f - chairDistance), dir.ToRotation());
				objectsSpawned.Add(meshRenderer.transform);
				yield return null;
			}
		}
		room.AddItemSpawns(objectsSpawned);
		_ = PlaceObject(teachDeskPre, new Vector3(deskPos.x, 0f, deskPos.y), dir.ToRotation()).transform;
		Activity activity = PlaceObject(activityPre, new Vector3(deskPos.x, 0f, deskPos.y), room.dir.ToRotation());
		activity.room = room;
		Notebook notebook = PlaceObject(notebookPre, new Vector3(deskPos.x, 0.5f, deskPos.y), default);
		lg.Ec.AddNotebook(notebook);
		Singleton<BaseGameManager>.Instance.AddNotebookTotal(1);
		activity.SetNotebook(notebook);
		notebook.gameObject.SetActive(value: false);
		building = false;
	}
}
