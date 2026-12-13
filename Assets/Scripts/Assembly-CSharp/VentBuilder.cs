using System;
using System.Collections.Generic;
using UnityEngine;

public class VentBuilder : ObjectBuilder
{
	[SerializeField]
	private Transform ventStriaghtPre;

	[SerializeField]
	private Transform ventCornerPre;

	[SerializeField]
	private Transform ventTPre;

	public override void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
		List<TileController> list = new List<TileController>();
		foreach (TileController newTile in room.GetNewTileList())
		{
			if (!newTile.open && !newTile.containsObject)
			{
				list.Add(newTile);
			}
		}
		TileController startTile = list[cRng.Next(0, list.Count)];
		TileController targetTile = list[cRng.Next(0, list.Count)];
		ec.FindPath(startTile, targetTile, PathType.Nav, out var path, out var _);
		bool flag = true;
		for (int i = 0; (i < path.Count) & flag; i++)
		{
			if (!path[i].open && !path[i].containsObject && (path[i].shape == TileShape.Straight || path[i].shape == TileShape.Corner || path[i].shape == TileShape.Single))
			{
				BuildVent(path[i]);
			}
			else
			{
				flag = false;
			}
		}
	}

	private void BuildVent(TileController tile)
	{
		Transform transform = null;
		if (tile.shape == TileShape.Straight)
		{
			transform = UnityEngine.Object.Instantiate(ventStriaghtPre, tile.transform);
			if (tile.ConstBin == 5)
			{
				transform.transform.eulerAngles = new Vector3(0f, 90f, 0f);
			}
		}
		else if (tile.shape == TileShape.Corner)
		{
			transform = UnityEngine.Object.Instantiate(ventCornerPre, tile.transform);
			if (tile.ConstBin == 3)
			{
				transform.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			}
			else if (tile.ConstBin == 6)
			{
				transform.transform.eulerAngles = new Vector3(0f, 270f, 0f);
			}
			else if (tile.ConstBin == 9)
			{
				transform.transform.eulerAngles = new Vector3(0f, 90f, 0f);
			}
		}
		else if (tile.shape == TileShape.Single)
		{
			transform = UnityEngine.Object.Instantiate(ventTPre, tile.transform);
			if (tile.ConstBin == 1)
			{
				transform.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			}
			else if (tile.ConstBin == 2)
			{
				transform.transform.eulerAngles = new Vector3(0f, 270f, 0f);
			}
			else if (tile.ConstBin == 8)
			{
				transform.transform.eulerAngles = new Vector3(0f, 90f, 0f);
			}
		}
		transform.transform.position = tile.transform.position;
		tile.containsObject = true;
	}
}
