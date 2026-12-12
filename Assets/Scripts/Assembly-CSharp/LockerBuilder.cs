using System;
using System.Collections.Generic;
using UnityEngine;

public class LockerBuilder : HallBuilder
{
	[SerializeField]
	private MeshRenderer lockerPre;

	[SerializeField]
	private MeshRenderer hideLockerPre;

	[SerializeField]
	private float hideableChance = 2f;

	[SerializeField]
	private int minLockers = 15;

	[SerializeField]
	private int maxLockers = 40;

	private int totalLockers;

	private int lockerCount;

	private int currentSign;

	public override void Build(TileController tile, EnvironmentController ec, System.Random cRNG)
	{
		lockerCount = cRNG.Next(minLockers, maxLockers);
		Direction direction = tile.RandomDirection(cRNG);
		if (direction == Direction.Null)
		{
			return;
		}
		List<Direction> list = direction.PerpendicularList();
		List<TileController> list2 = new List<TileController>();
		list2.Add(tile);
		while (totalLockers < lockerCount && list2.Count > 0)
		{
			TileController tileController = list2[0];
			list2.RemoveAt(0);
			if (direction == Direction.North || direction == Direction.South)
			{
				currentSign = (int)Mathf.Sign(tileController.position.x - tile.position.x) * direction.ToIntVector2().z;
			}
			else
			{
				currentSign = (int)Mathf.Sign(tileController.position.z - tile.position.z) * direction.ToIntVector2().x;
			}
			AddLockers(tileController, direction, currentSign, cRNG);
			foreach (Direction item in list)
			{
				if (!Directions.OpenDirectionsFromBin(tile.ConstBin).Contains(item))
				{
					continue;
				}
				IntVector2 intVector = item.ToIntVector2();
				IntVector2 coordinate = new IntVector2(tileController.position.x + intVector.x, tileController.position.z + intVector.z);
				if (ec.ContainsCoordinates(coordinate) && ec.tiles[coordinate.x, coordinate.z] != null)
				{
					TileController tileController2 = ec.tiles[coordinate.x, coordinate.z];
					Directions.ClosedDirectionsFromBin(tileController2.ConstBin);
					if (!tileController2.containsObject && Directions.ClosedDirectionsFromBin(tileController2.ConstBin).Contains(direction) && !tileController2.WallCovered(direction))
					{
						list2.Add(tileController2);
					}
				}
			}
		}
	}

	private void AddLockers(TileController tile, Direction dir, int sign, System.Random cRNG)
	{
		if (tile.containsObject || tile.WallCovered(dir))
		{
			return;
		}
		for (int i = -2 * sign; i <= 2 && i >= -2; i += sign)
		{
			if (totalLockers >= lockerCount)
			{
				break;
			}
			MeshRenderer meshRenderer = null;
			meshRenderer = ((!((float)cRNG.NextDouble() * 100f < hideableChance)) ? UnityEngine.Object.Instantiate(lockerPre, tile.transform) : UnityEngine.Object.Instantiate(hideLockerPre, tile.transform));
			meshRenderer.transform.rotation = dir.ToRotation();
			IntVector2 intVector = dir.ToIntVector2();
			meshRenderer.transform.position = tile.transform.position + new Vector3(intVector.x * 4 + i * 2 * intVector.z, 0f, intVector.z * 4 + i * 2 * intVector.x);
			totalLockers++;
			tile.containsObject = true;
			tile.CoverWall(dir, covered: true);
		}
	}
}
