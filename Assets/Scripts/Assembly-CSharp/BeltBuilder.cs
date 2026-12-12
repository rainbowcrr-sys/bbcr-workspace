using System;
using System.Collections.Generic;
using UnityEngine;

public class BeltBuilder : ObjectBuilder
{
	[SerializeField]
	private BeltManager beltManagerPre;

	private BeltManager beltManager;

	[SerializeField]
	private GameButton buttonPre;

	[SerializeField]
	private MeshRenderer beltPre;

	[SerializeField]
	[Range(0f, 100f)]
	private float buttonChance;

	[SerializeField]
	private int buttonRange = 3;

	[SerializeField]
	private int minHallSize = 6;

	public override void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
		List<List<TileController>> list = ec.FindHallways();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Count < minHallSize)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		if (list.Count <= 0)
		{
			Debug.LogWarning("No halls were found for the conveyor belt builder.");
			return;
		}
		List<TileController> list2 = list[cRng.Next(0, list.Count)];
		beltManager = UnityEngine.Object.Instantiate(beltManagerPre, room.transform);
		beltManager.Initialize();
		Direction dir = (((list2[0].position - list2[list2.Count - 1].position).x == 0) ? ((cRng.Next(0, 2) != 0) ? Direction.South : Direction.North) : ((cRng.Next(0, 2) == 0) ? Direction.East : Direction.West));
		TileController tileController = null;
		List<TileController> list3 = new List<TileController>();
		foreach (TileController item in list2)
		{
			if (!item.containsObject || item.doorHere)
			{
				list3.Add(item);
				tileController = item;
				continue;
			}
			break;
		}
		if (tileController != null)
		{
			_ = list2[0].position - tileController.position;
			if ((float)cRng.NextDouble() * 100f < buttonChance)
			{
				GameButton.BuildInArea(ec, list2[0].position, tileController.position, buttonRange, beltManager.gameObject, buttonPre, cRng);
			}
			Build(ec, list3, dir, beltManager);
		}
	}

	public override void Load(EnvironmentController ec, List<IntVector2> pos, List<Direction> dir)
	{
		base.Load(ec, pos, dir);
		if (pos.Count < 2 || dir.Count < 1)
		{
			return;
		}
		List<TileController> list = new List<TileController>();
		IntVector2 intVector = IntVector2.CombineLowest(pos[0], pos[1]);
		IntVector2 intVector2 = IntVector2.CombineGreatest(pos[0], pos[1]);
		IntVector2 position = default;
		for (int i = intVector.x; i <= intVector2.x; i++)
		{
			for (int j = intVector.z; j <= intVector2.z; j++)
			{
				position.x = i;
				position.z = j;
				if (ec.TileFromPos(position) != null)
				{
					list.Add(ec.TileFromPos(position));
				}
			}
		}
		beltManager = UnityEngine.Object.Instantiate(beltManagerPre, list[0].room.transform);
		beltManager.Initialize();
		Build(ec, list, dir[0], beltManager);
	}

	private void Build(EnvironmentController ec, List<TileController> tilesToBuild, Direction dir, BeltManager beltManager)
	{
		beltManager.SetDirection(dir);
		IntVector2 intVector = new IntVector2(ec.levelSize.x, ec.levelSize.z);
		IntVector2 intVector2 = new IntVector2(0, 0);
		foreach (TileController item in tilesToBuild)
		{
			if (item.position.x <= intVector.x && item.position.z <= intVector.z)
			{
				intVector = item.position;
			}
			if (item.position.x >= intVector2.x && item.position.z >= intVector2.z)
			{
				intVector2 = item.position;
			}
			BuildBelt(item, dir);
		}
		Vector3 position = new Vector3(((float)intVector2.x - (float)intVector.x) / 2f + (float)intVector.x, 5f, ((float)intVector2.z - (float)intVector.z) / 2f + (float)intVector.z);
		position.x = position.x * 10f + 5f;
		position.z = position.z * 10f + 5f;
		beltManager.transform.position = position;
		Vector3 size = new Vector3((float)(intVector2.x - intVector.x) * 10f + 10f, 10f, (float)(intVector2.z - intVector.z) * 10f + 10f);
		beltManager.BoxCollider.size = size;
	}

	private void BuildBelt(TileController tile, Direction dir)
	{
		MeshRenderer meshRenderer = UnityEngine.Object.Instantiate(beltPre, tile.transform);
		meshRenderer.transform.rotation = dir.ToRotation();
		meshRenderer.transform.eulerAngles += Vector3.right * 90f;
		tile.containsObject = true;
		beltManager.AddBelt(meshRenderer);
	}
}
