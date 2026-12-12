using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ObjectPlacer
{
	[SerializeField]
	private GameObject prefab;

	public List<TileShape> eligibleShapes = new List<TileShape>();

	[SerializeField]
	private int min = 1;

	[SerializeField]
	private int max = 5;

	[SerializeField]
	private bool useWallDir;

	[SerializeField]
	private bool useOpenDir;

	[SerializeField]
	private bool includeOpen = true;

	[SerializeField]
	private bool group;

	[SerializeField]
	private bool coverWall;

	private List<GameObject> objectsPlaced = new List<GameObject>();

	private List<Direction> objectDirections = new List<Direction>();

	public List<GameObject> ObjectsPlaced => objectsPlaced;

	public List<Direction> ObjectDirections => objectDirections;

	public void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
		List<TileController> tilesOfShape = room.GetTilesOfShape(eligibleShapes, includeOpen);
		int num = cRng.Next(min, max + 1);
		List<Direction> list = new List<Direction>();
		for (int i = 0; i < num; i++)
		{
			if (tilesOfShape.Count <= 0)
			{
				break;
			}
			int index = cRng.Next(0, tilesOfShape.Count);
			list.Clear();
			if (useOpenDir)
			{
				list.AddRange(Directions.OpenDirectionsFromBin(tilesOfShape[index].ConstBin));
			}
			if (useWallDir)
			{
				list.AddRange(Directions.ClosedDirectionsFromBin(tilesOfShape[index].ConstBin));
			}
			Direction direction = Direction.North;
			if (list.Count > 0)
			{
				direction = list[cRng.Next(0, list.Count)];
			}
			else
			{
				Debug.LogWarning("ObjectPlacer for " + prefab.transform.name + " found no eligible directions, so it defaulted to north.");
			}
			objectsPlaced.Add(ec.InstatiateEnvironmentObject(prefab, tilesOfShape[index], direction));
			objectDirections.Add(direction);
			tilesOfShape[index].containsObject = true;
			tilesOfShape[index].CoverWall(direction, coverWall);
			tilesOfShape.RemoveAt(index);
		}
	}
}
