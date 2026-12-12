using System;
using System.Collections.Generic;
using UnityEngine;

public class SwingDoorBuilder : ObjectBuilder
{
	private List<List<TileController>> hallways;

	[SerializeField]
	private SwingDoor swingDoorPre;

	[SerializeField]
	private float spawnChance = 0.2f;

	[SerializeField]
	private int minHallLength = 5;

	public override void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
		hallways = new List<List<TileController>>(ec.FindHallways());
		for (int i = 0; i < hallways.Count; i++)
		{
			if (hallways[i].Count < minHallLength || !((float)cRng.NextDouble() < spawnChance))
			{
				continue;
			}
			List<TileController> list = new List<TileController>();
			foreach (TileController item in hallways[i])
			{
				if (item.shape == TileShape.Straight && !item.containsObject)
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				TileController tileController = list[cRng.Next(0, list.Count)];
				List<Direction> list2 = Directions.OpenDirectionsFromBin(tileController.ConstBin);
				Direction direction = list2[cRng.Next(0, list2.Count)];
				IntVector2 intVector = direction.ToIntVector2();
				TileController tileController2 = ec.tiles[tileController.position.x + intVector.x, tileController.position.z + intVector.z];
				SwingDoor swingDoor = UnityEngine.Object.Instantiate(swingDoorPre, tileController.room.transform);
				swingDoor.transform.position = tileController.transform.position;
				swingDoor.transform.rotation = direction.ToRotation();
				swingDoor.ec = ec;
				swingDoor.position = tileController.position;
				swingDoor.bOffset = direction.ToIntVector2();
				swingDoor.direction = direction;
				tileController.containsObject = true;
				if (tileController2 != null)
				{
					tileController2.containsObject = true;
				}
			}
		}
	}
}
