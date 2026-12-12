using System;
using UnityEngine;

public class GenericHallBuilder : ObjectBuilder
{
	[SerializeField]
	private ObjectPlacer objectPlacer;

	public override void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
		objectPlacer.Build(ec, room, cRng);
	}
}
