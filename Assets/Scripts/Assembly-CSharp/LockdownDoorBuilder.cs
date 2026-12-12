using System;
using System.Collections.Generic;
using UnityEngine;

public class LockdownDoorBuilder : ObjectBuilder
{
	[SerializeField]
	private LockdownDoor doorPre;

	[SerializeField]
	private GameButton buttonPre;

	[SerializeField]
	private List<TileShape> tileShapes = new List<TileShape>
	{
		TileShape.Straight,
		TileShape.Single
	};

	[SerializeField]
	private int maxAttempts = 10;

	[SerializeField]
	private int buttonRange;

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
			LockdownDoor lockdownDoor = UnityEngine.Object.Instantiate(doorPre, room.transform);
			Direction direction = tileController.AllOpenNavDirections[cRng.Next(0, tileController.AllOpenNavDirections.Count)];
			tileController.containsObject = true;
			lockdownDoor.transform.position = tileController.transform.position;
			lockdownDoor.transform.rotation = direction.ToRotation();
			lockdownDoor.ec = ec;
			lockdownDoor.position = tileController.position;
			lockdownDoor.bOffset = direction.ToIntVector2();
			lockdownDoor.direction = direction;
			if (GameButton.BuildInArea(ec, tileController.position, tileController.position, buttonRange, lockdownDoor.gameObject, buttonPre, cRng) == null)
			{
				UnityEngine.Object.Destroy(lockdownDoor.gameObject);
			}
		}
		else
		{
			Debug.LogWarning("Lockdown door builder was unable to find a valid position for the door!");
		}
	}
}
