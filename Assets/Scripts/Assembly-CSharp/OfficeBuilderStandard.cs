using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OfficeBuilderStandard : OfficeBuilderBase
{
	[SerializeField]
	private RandomObjectSpawner deskSpawner;

	[SerializeField]
	private ObjectPlacer deskPlacer;

	[SerializeField]
	private WindowObject windowObject;

	[SerializeField]
	private float windowChance = 50f;

	public override void Finish()
	{
	}

	public override void Build()
	{
		base.Build();
		builder = Builder();
		StartCoroutine(builder);
	}

	private IEnumerator Builder()
	{
		while (!lg.DoorsFinished)
		{
			yield return null;
		}
		List<TileShape> shapes = new List<TileShape>
		{
			TileShape.Single,
			TileShape.Corner
		};
		List<TileController> tilesOfShape = room.GetTilesOfShape(shapes, includeOpen: true);
		List<NPC> list = new List<NPC>(lg.Ec.npcsToSpawn);
		for (int i = 0; i < 5; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			if (tilesOfShape.Count <= 0)
			{
				break;
			}
			int index = cRNG.Next(0, tilesOfShape.Count);
			int index2 = cRNG.Next(0, list.Count);
			room.ec.BuildPoster(list[index2].Poster, tilesOfShape[index], tilesOfShape[index].RandomFreeDirection(cRNG));
			tilesOfShape.RemoveAt(index);
			list.RemoveAt(index2);
		}
		foreach (TileController item in tilesOfShape)
		{
			if (cRNG.NextDouble() * 100.0 < (double)windowChance)
			{
				lg.Ec.BuildWindow(item, item.wallDirections[cRNG.Next(0, item.wallDirections.Length)], windowObject);
			}
		}
		deskPlacer.Build(lg.Ec, room, cRNG);
		tapePlayer.transform.position = deskPlacer.ObjectsPlaced[0].transform.position + Vector3.up * 5f;
		deskSpawner.SetRange(lg.Ec.RealRoomMin(room), lg.Ec.RealRoomMax(room));
		deskSpawner.StartSpawner(lg.Ec, new System.Random(cRNG.Next()));
		room.AddItemSpawns(deskSpawner.ObjectsSpawned);
		while (!deskSpawner.Finished)
		{
			yield return null;
		}
		building = false;
	}
}
