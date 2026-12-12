using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
	public List<IntVector2> activeTiles = new List<IntVector2>();

	[SerializeField]
	private WeightedTransform[] weightedObjects = new WeightedTransform[0];

	[SerializeField]
	private System.Random cRng = new System.Random();

	[SerializeField]
	private float objectChance = 1.5f;

	[SerializeField]
	private int patchesToSpawn = 2;

	[SerializeField]
	private int minPatchSize = 3;

	[SerializeField]
	private int maxPatchSize = 3;

	[SerializeField]
	private int minConnectionsPerPatch = 3;

	[SerializeField]
	private int maxConnectionsPerPatch = 4;

	[SerializeField]
	private int maxPatchAttempts = 100;

	private bool finished;

	public bool Finished => finished;

	public void StartGenerator(RoomController room, System.Random rng)
	{
		cRng = new System.Random(rng.Next());
		StartCoroutine(Generate(room));
	}

	private IEnumerator Generate(RoomController room)
	{
		IntVector2 pos = new IntVector2(0, 0);
		List<TileController> tilesToConnect = new List<TileController>();
		new List<TileShape>();
		yield return null;
		for (int i = 0; i < patchesToSpawn; i++)
		{
			bool flag = false;
			int num = 0;
			List<TileController> list = new List<TileController>();
			IntVector2 intVector = new IntVector2(cRng.Next(minPatchSize, maxPatchSize + 1), cRng.Next(minPatchSize, maxPatchSize + 1));
			IntVector2 position = default;
			while (!flag && num <= maxPatchAttempts)
			{
				flag = true;
				num++;
				pos.x = cRng.Next(1, room.size.x - intVector.x);
				pos.z = cRng.Next(1, room.size.z - intVector.z);
				for (int j = 0; j < intVector.x; j++)
				{
					for (int k = 0; k < intVector.z; k++)
					{
						position.x = room.position.x + pos.x + j;
						position.z = room.position.z + pos.z + k;
						if (room.ec.TileFromPos(position) != null)
						{
							flag = false;
							break;
						}
					}
				}
			}
			if (num < 100)
			{
				for (int l = 0; l < intVector.x; l++)
				{
					for (int m = 0; m < intVector.z; m++)
					{
						position.x = room.position.x + pos.x + l;
						position.z = room.position.z + pos.z + m;
						room.ec.CreateTile(0, room.transform, position, room);
					}
				}
				for (int n = 0; n < intVector.x; n++)
				{
					for (int num2 = 0; num2 < intVector.z; num2++)
					{
						position.x = room.position.x + pos.x + n;
						position.z = room.position.z + pos.z + num2;
						room.ec.UpdateTile(position);
						if (room.ec.TileFromPos(position).shape == TileShape.Single)
						{
							list.Add(room.ec.TileFromPos(position));
						}
					}
				}
			}
			else
			{
				Debug.LogWarning("Maze generator ran out of attempts to build a patch!");
			}
			int num3 = 0;
			int num4 = cRng.Next(minConnectionsPerPatch, maxConnectionsPerPatch + 1);
			while (num3 < num4 && list.Count > 0)
			{
				int index = cRng.Next(0, list.Count);
				if (room.ContainsCoordinates(list[index].position + list[index].wallDirections[0].ToIntVector2()) && room.ec.TileFromPos(list[index].position + list[index].wallDirections[0].ToIntVector2()) == null)
				{
					tilesToConnect.Add(list[index]);
					num3++;
				}
				list.RemoveAt(index);
			}
			yield return null;
		}
		List<Direction> potentialDirs = new List<Direction>();
		pos.x = 0;
		pos.z = 0;
		room.ec.CreateTile(15, room.transform, pos + room.position, room);
		activeTiles.Add(pos);
		while (activeTiles.Count > 0)
		{
			int index2 = ((!((float)cRng.NextDouble() * 100f < 10f)) ? (activeTiles.Count - 1) : cRng.Next(0, activeTiles.Count));
			TileController tileController = room.ec.TileFromPos(activeTiles[index2] + room.position);
			room.ec.FillUnfilledDirections(tileController, potentialDirs);
			for (int num5 = 0; num5 < potentialDirs.Count; num5++)
			{
				if (!room.ContainsCoordinates(tileController.position + potentialDirs[num5].ToIntVector2()))
				{
					potentialDirs.RemoveAt(num5);
					num5--;
				}
			}
			if (potentialDirs.Count > 0)
			{
				Direction direction = potentialDirs[cRng.Next(0, potentialDirs.Count)];
				IntVector2 position2 = tileController.position;
				room.ec.CreateTile(tileController.ConstBin - (1 << (int)direction), room.transform, position2, room);
				room.ec.CreateTile(15 - (1 << (int)direction.GetOpposite()), room.transform, position2 + direction.ToIntVector2(), room);
				activeTiles.Add(position2 + direction.ToIntVector2() - room.position);
				if (weightedObjects.Length != 0 && (float)cRng.NextDouble() * 100f < objectChance)
				{
					WeightedSelection<Transform>[] items = weightedObjects;
					UnityEngine.Object.Instantiate(WeightedSelection<Transform>.ControlledRandomSelection(items, cRng)).position = room.ec.TileFromPos(position2).transform.position;
				}
				yield return null;
			}
			else
			{
				activeTiles.RemoveAt(index2);
			}
		}
		foreach (TileController item in tilesToConnect)
		{
			room.ec.ConnectTiles(item.position, item.wallDirections[0], keepContents: false);
			yield return null;
		}
		finished = true;
	}
}
