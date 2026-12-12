using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeskBuilderStandard : RoomBuilder
{
	[SerializeField]
	private MeshRenderer deskPre;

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
		int num = 1;
		int xEnd = room.size.x - 1;
		int zStart = 1;
		int zEnd = room.size.z - 1;
		Vector2 vector = default;
		switch (room.dir)
		{
		case Direction.North:
			zEnd = room.size.z - 2;
			vector.y = room.size.z - 1;
			vector.x = (float)room.size.x / 2f;
			break;
		case Direction.East:
			xEnd = room.size.x - 2;
			vector.x = room.size.x - 1;
			vector.y = (float)room.size.z / 2f;
			break;
		case Direction.South:
			zStart = 2;
			vector.y = 1f;
			vector.x = (float)room.size.x / 2f;
			break;
		case Direction.West:
			num = 2;
			vector.x = 1f;
			vector.y = (float)room.size.z / 2f;
			break;
		}
		List<Transform> desksPlaced = new List<Transform>();
		for (int x = num; x < xEnd; x++)
		{
			for (int z = zStart; z < zEnd; z++)
			{
				Vector3 vector2 = new Vector3(0.5f, 0f, 0.5f);
				MeshRenderer meshRenderer = PlaceObject(deskPre, new Vector3(x, 0f, z) + vector2, room.dir.ToRotation());
				desksPlaced.Add(meshRenderer.transform);
				yield return null;
			}
		}
		room.AddItemSpawns(desksPlaced);
		building = false;
	}
}
