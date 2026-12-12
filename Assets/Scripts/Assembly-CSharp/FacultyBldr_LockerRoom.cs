using System.Collections.Generic;
using UnityEngine;

public class FacultyBldr_LockerRoom : FacultyBuilderBasic
{
	private List<TileShape> lockerTileShapes = new List<TileShape>();

	[SerializeField]
	private LockerBuilder lockerBuilder;

	protected override void Build2()
	{
		lockerTileShapes.Add(TileShape.Single);
		if (lockerTileShapes.Count > 0)
		{
			List<TileController> tilesOfShape = room.GetTilesOfShape(lockerTileShapes, includeOpen: true);
			lockerBuilder.Build(tilesOfShape[cRNG.Next(0, tilesOfShape.Count - 1)], room.ec, cRNG);
		}
	}
}
