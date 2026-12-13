using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FacultyBuilderStandard : FacultyBuilderBase
{
	[SerializeField]
	private RandomObjectSpawner deskSpawner;

	[SerializeField]
	private WindowObject windowObject;

	[SerializeField]
	private float windowChance = 10f;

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
		foreach (TileController item in room.GetTilesOfShape(shapes, includeOpen: true))
		{
			if (item.HasFreeWall && cRNG.NextDouble() * 100.0 < (double)windowChance)
			{
				lg.Ec.BuildWindow(item, item.RandomFreeDirection(cRNG), windowObject);
			}
		}
		deskSpawner.SetRange(lg.Ec.RealRoomMin(room), lg.Ec.RealRoomMax(room));
		deskSpawner.StartSpawner(lg.Ec, new System.Random(cRNG.Next()));
		while (!deskSpawner.Finished)
		{
			yield return null;
		}
		room.AddItemSpawns(deskSpawner.ObjectsSpawned);
		building = false;
	}
}
