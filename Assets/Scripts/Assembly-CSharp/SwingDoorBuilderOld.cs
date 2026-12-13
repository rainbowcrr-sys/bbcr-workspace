using System;
using System.Collections.Generic;
using UnityEngine;

public class SwingDoorBuilderOld : HallBuilder
{
	[SerializeField]
	private SwingDoor swingDoorPre;

	public override void Build(TileController tile, EnvironmentController ec, System.Random cRNG)
	{
		if (tile.shape == TileShape.Straight || tile.shape == TileShape.End)
		{
			List<Direction> list = Directions.OpenDirectionsFromBin(tile.ConstBin);
			Direction direction = list[cRNG.Next(0, list.Count)];
			IntVector2 intVector = direction.ToIntVector2();
			TileController tileController = ec.tiles[tile.position.x + intVector.x, tile.position.z + intVector.z];
			SwingDoor swingDoor = UnityEngine.Object.Instantiate(swingDoorPre, tile.room.transform);
			swingDoor.transform.position = tile.transform.position;
			swingDoor.transform.rotation = direction.ToRotation();
			swingDoor.ec = ec;
			swingDoor.position = tile.position;
			swingDoor.bOffset = direction.ToIntVector2();
			swingDoor.direction = direction;
			_ = tileController != null;
		}
	}
}
