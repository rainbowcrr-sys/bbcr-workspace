using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MathMachineRoom : RoomBuilder
{
	[SerializeField]
	private Activity activityPre;

	[SerializeField]
	private Notebook notebookPre;

	[SerializeField]
	private WeightedRoomBuilder[] secondaryBuilders = new WeightedRoomBuilder[0];

	private Direction dir;

	public override void Setup(LevelBuilder lg, RoomController room, System.Random rng)
	{
		base.Setup(lg, room, rng);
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
		room.dir = dir;
		_ = room.size;
		_ = room.size;
		Vector2 vector = default;
		switch (room.dir)
		{
		case Direction.North:
			_ = room.size;
			vector.y = room.size.z - 1;
			vector.x = (float)room.size.x / 2f;
			break;
		case Direction.East:
			_ = room.size;
			vector.x = room.size.x - 1;
			vector.y = (float)room.size.z / 2f;
			break;
		case Direction.South:
			vector.y = 1f;
			vector.x = (float)room.size.x / 2f;
			break;
		case Direction.West:
			vector.x = 1f;
			vector.y = (float)room.size.z / 2f;
			break;
		}
		Activity activity = PlaceObject(activityPre, new Vector3(vector.x, 0f, vector.y), room.dir.ToRotation());
		activity.room = room;
		Notebook notebook = PlaceObject(notebookPre, new Vector3(vector.x, 0.5f, vector.y), default);
		lg.Ec.AddNotebook(notebook);
		Singleton<BaseGameManager>.Instance.AddNotebookTotal(1);
		activity.SetNotebook(notebook);
		notebook.gameObject.SetActive(value: false);
		if (secondaryBuilders.Length != 0)
		{
			WeightedSelection<RoomBuilder>[] items = secondaryBuilders;
			RoomBuilder secondaryBuilder = UnityEngine.Object.Instantiate(WeightedSelection<RoomBuilder>.ControlledRandomSelection(items, cRNG), room.transform);
			secondaryBuilder.Setup(lg, room, cRNG);
			secondaryBuilder.Build();
			while (secondaryBuilder.Building)
			{
				yield return null;
			}
		}
		building = false;
	}
}
