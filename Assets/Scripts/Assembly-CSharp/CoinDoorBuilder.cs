using System;
using System.Collections.Generic;
using UnityEngine;

public class CoinDoorBuilder : ObjectBuilder
{
	[SerializeField]
	private SwingDoor doorPre;

	[SerializeField]
	private List<TileShape> tileShapes = new List<TileShape> { TileShape.Straight };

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
			Door door = UnityEngine.Object.Instantiate(doorPre, room.transform);
			Direction dir = tileController.AllOpenNavDirections[cRng.Next(0, tileController.AllOpenNavDirections.Count)];
			ec.SetupDoor(door, tileController, dir);
		}
		else
		{
			Debug.LogWarning("One-way door builder was unable to find a valid position for the wall!");
		}
	}
}
