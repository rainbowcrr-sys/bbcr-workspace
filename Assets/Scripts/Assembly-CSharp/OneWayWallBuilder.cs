using System;
using System.Collections.Generic;
using UnityEngine;

public class OneWayWallBuilder : ObjectBuilder
{
	[SerializeField]
	private OneWayWall wallPre;

	[SerializeField]
	private List<TileShape> tileShapes = new List<TileShape>
	{
		TileShape.Straight,
		TileShape.Single
	};

	[SerializeField]
	private int maxAttempts = 10;

	public override void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
		int num = 0;
		List<TileController> tilesOfShape = room.GetTilesOfShape(tileShapes, includeOpen: true);
		TileController tileController = null;
		while (tileController == null && tilesOfShape.Count > 0 && num < maxAttempts)
		{
			int index = cRng.Next(0, tilesOfShape.Count);
			num++;
			if (ec.TrapCheck(tilesOfShape[index]) || tilesOfShape[index].open)
			{
				tilesOfShape.Remove(tilesOfShape[index]);
			}
			else
			{
				tileController = tilesOfShape[index];
			}
		}
		if (tileController != null)
		{
			OneWayWall oneWayWall = UnityEngine.Object.Instantiate(wallPre, room.transform);
			Direction direction = tileController.AllOpenNavDirections[cRng.Next(0, tileController.AllOpenNavDirections.Count)];
			tileController.Block(direction, block: true);
			tileController.containsObject = true;
			oneWayWall.transform.position = tileController.transform.position;
			oneWayWall.transform.rotation = direction.ToRotation();
		}
		else
		{
			Debug.LogWarning("One-way wall builder was unable to find a valid position for the wall!");
		}
	}
}
