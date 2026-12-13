using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LibraryCreator : SpecialRoomCreator
{
	[SerializeField]
	private MazeGenerator mazeGenerator;

	[SerializeField]
	private Door doorPre;

	[SerializeField]
	private BoxCollider trigger;

	[SerializeField]
	private WeightedItemObject[] items = new WeightedItemObject[0];

	[SerializeField]
	private int maxEndItems = 2;

	[SerializeField]
	private int lightSpacing = 3;

	public override void Initialize(EnvironmentController ec)
	{
		base.Initialize(ec);
		lg.AddSpecialRoomToExpand(room);
	}

	public override void AfterExpansion()
	{
		base.AfterExpansion();
		postExpansionFinished = false;
		foreach (TileController newTile in room.GetNewTileList())
		{
			Object.Destroy(newTile.gameObject);
		}
		mazeGenerator.StartGenerator(room, cRNG);
		StartCoroutine(WaitForMaze());
	}

	private IEnumerator WaitForMaze()
	{
		while (!mazeGenerator.Finished)
		{
			yield return null;
		}
		postExpansionFinished = true;
	}

	public override void BeforeUpdatingTiles()
	{
		base.BeforeUpdatingTiles();
		SetDoorsForOppositeSides(doorPre);
		for (int i = 0; i < 2; i++)
		{
			lg.AddRandomDoor(room, doorPre, oneDoorPerRoom: false, oneDirPerRoom: true);
		}
	}

	public override void AfterUpdatingTiles()
	{
		base.AfterUpdatingTiles();
		foreach (TileController newTile in room.GetNewTileList())
		{
			newTile.silent = true;
			if (!newTile.doorHere)
			{
				continue;
			}
			foreach (Direction allOpenNavDirection in newTile.AllOpenNavDirections)
			{
				room.ec.TileFromPos(newTile.position + allOpenNavDirection.ToIntVector2()).silent = true;
			}
		}
		float num = lg.Ec.RealRoomMax(room).x - lg.Ec.RealRoomMin(room).x;
		float num2 = lg.Ec.RealRoomMax(room).z - lg.Ec.RealRoomMin(room).z;
		Vector3 vector = new Vector3(num, 10f, num2);
		trigger.size = vector;
		Vector3 center = new Vector3(lg.Ec.RealRoomMax(room).x - num / 2f, 5f, lg.Ec.RealRoomMax(room).z - num2 / 2f);
		trigger.center = center;
		List<TileController> list = new List<TileController>();
		List<TileShape> shapes = new List<TileShape> { TileShape.End };
		list = room.GetTilesOfShape(shapes, includeOpen: false);
		if (list.Count > 0)
		{
			for (int i = 0; i < maxEndItems; i++)
			{
				if (list.Count <= 0)
				{
					break;
				}
				int index = cRNG.Next(0, list.Count);
				EnvironmentController ec = room.ec;
				RoomController roomController = room;
				WeightedSelection<ItemObject>[] array = items;
				ec.CreateItem(roomController, WeightedSelection<ItemObject>.ControlledRandomSelection(array, cRNG), list[index].transform.position + Vector3.up * 5f);
				list.RemoveAt(index);
			}
		}
		TileController tileController = null;
		for (int j = 0; j < room.size.x; j++)
		{
			for (int k = 0; k < room.size.z; k++)
			{
				if (j % lightSpacing == 0 && k % lightSpacing == 0)
				{
					tileController = room.ec.tiles[j + room.position.x, k + room.position.z];
					if (room.lightPre != null)
					{
						Object.Instantiate(room.lightPre, tileController.transform);
					}
					room.ec.GenerateLight(tileController, lg.ld.standardLightColor, lg.ld.standardLightStrength);
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			AudioListener.volume = 0f;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			AudioListener.volume = 1f;
		}
	}

	private void OnDestroy()
	{
		AudioListener.volume = 1f;
	}
}
