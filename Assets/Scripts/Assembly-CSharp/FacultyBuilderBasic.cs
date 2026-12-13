using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FacultyBuilderBasic : FacultyBuilderBase
{
	[SerializeField]
	protected List<ObjectPlacer> objectPlacers = new List<ObjectPlacer>();

	[SerializeField]
	protected List<RandomObjectSpawner> objectSpawners = new List<RandomObjectSpawner>();

	public override void Finish()
	{
	}

	public override void Build()
	{
		base.Build();
		builder = Builder();
		StartCoroutine(builder);
	}

	private protected IEnumerator Builder()
	{
		while (!lg.DoorsFinished)
		{
			yield return null;
		}
		Build2();
		foreach (ObjectPlacer objectPlacer in objectPlacers)
		{
			objectPlacer.Build(lg.Ec, room, cRNG);
		}
		foreach (RandomObjectSpawner current in objectSpawners)
		{
			current.SetRange(lg.Ec.RealRoomMin(room), lg.Ec.RealRoomMax(room));
			current.StartSpawner(lg.Ec, new System.Random(cRNG.Next()));
			while (!current.Finished)
			{
				yield return null;
			}
			room.AddItemSpawns(current.ObjectsSpawned);
		}
		building = false;
	}
}
