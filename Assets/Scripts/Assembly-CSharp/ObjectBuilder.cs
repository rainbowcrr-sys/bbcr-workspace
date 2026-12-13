using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectBuilder : MonoBehaviour
{
	public Obstacle obstacle;

	public virtual void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
	}

	public virtual void Load(EnvironmentController ec, List<IntVector2> pos, List<Direction> dir)
	{
	}
}
