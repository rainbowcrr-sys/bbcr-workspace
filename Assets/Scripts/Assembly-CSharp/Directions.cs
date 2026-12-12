using System;
using System.Collections.Generic;
using UnityEngine;

public static class Directions
{
	public const int Count = 4;

	private const float angleBuffer = 80f;

	private static IntVector2[] vectors = new IntVector2[4]
	{
		new IntVector2(0, 1),
		new IntVector2(1, 0),
		new IntVector2(0, -1),
		new IntVector2(-1, 0)
	};

	private static Vector3[] vector3s = new Vector3[4]
	{
		new Vector3(0f, 0f, 1f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 0f, -1f),
		new Vector3(-1f, 0f, 0f)
	};

	private static Direction[] opposites = new Direction[4]
	{
		Direction.South,
		Direction.West,
		Direction.North,
		Direction.East
	};

	private static Quaternion[] rotations = new Quaternion[4]
	{
		Quaternion.identity,
		Quaternion.Euler(0f, 90f, 0f),
		Quaternion.Euler(0f, 180f, 0f),
		Quaternion.Euler(0f, 270f, 0f)
	};

	public static Direction RandomDirection => (Direction)UnityEngine.Random.Range(0, 4);

	public static IntVector2[] Vectors => vectors;

	public static Direction ControlledRandomDirection(System.Random rng)
	{
		return (Direction)rng.Next(0, 4);
	}

	public static Direction FromInt(int i)
	{
		return (Direction)i;
	}

	public static IntVector2 ToIntVector2(this Direction direction)
	{
		return vectors[(int)direction];
	}

	public static Vector3 ToVector3(this Direction direction)
	{
		return vector3s[(int)direction];
	}

	public static Direction GetOpposite(this Direction direction)
	{
		return opposites[(int)direction];
	}

	public static Quaternion ToRotation(this Direction direction)
	{
		return rotations[(int)direction];
	}

	public static List<Direction> PerpendicularList(this Direction dir)
	{
		List<Direction> list = new List<Direction>();
		switch (dir)
		{
		case Direction.North:
			list.Add(Direction.East);
			list.Add(Direction.West);
			break;
		case Direction.East:
			list.Add(Direction.North);
			list.Add(Direction.South);
			break;
		case Direction.South:
			list.Add(Direction.East);
			list.Add(Direction.West);
			break;
		case Direction.West:
			list.Add(Direction.North);
			list.Add(Direction.South);
			break;
		}
		return list;
	}

	public static List<Direction> OpenDirectionsFromBin(int bin)
	{
		List<Direction> list = new List<Direction>();
		for (int i = 0; i < 4; i++)
		{
			if ((bin & (1 << i)) == 0)
			{
				list.Add((Direction)i);
			}
		}
		return list;
	}

	public static void FillOpenDirectionsFromBin(List<Direction> list, int bin)
	{
		list.Clear();
		for (int i = 0; i < 4; i++)
		{
			if ((bin & (1 << i)) == 0)
			{
				list.Add((Direction)i);
			}
		}
	}

	public static List<Direction> ClosedDirectionsFromBin(int bin)
	{
		List<Direction> list = new List<Direction>();
		for (int i = 0; i < 4; i++)
		{
			if ((bin & (1 << i)) > 0)
			{
				list.Add((Direction)i);
			}
		}
		return list;
	}

	public static void FillClosedDirectionsFromBin(List<Direction> list, int bin)
	{
		list.Clear();
		for (int i = 0; i < 4; i++)
		{
			if ((bin & (1 << i)) > 0)
			{
				list.Add((Direction)i);
			}
		}
	}

	public static bool ContainsDirection(this int val, Direction direction)
	{
		return (val & (1 << direction.Bit())) > 0;
	}

	public static List<Direction> All()
	{
		return new List<Direction>
		{
			Direction.North,
			Direction.East,
			Direction.South,
			Direction.West
		};
	}

	public static void FillWithAll(List<Direction> list)
	{
		list.Clear();
		list.Add(Direction.North);
		list.Add(Direction.East);
		list.Add(Direction.South);
		list.Add(Direction.West);
	}

	public static void DirsFromVector3(Vector3 vector, List<Direction> list)
	{
		list.Clear();
		float num = Vector3.SignedAngle(vector, Vector3.right, Vector3.up);
		if (num >= 10f && num <= 170f)
		{
			list.Add(Direction.North);
		}
		if (num >= -80f && num <= 80f)
		{
			list.Add(Direction.East);
		}
		if (num >= -170f && num <= -10f)
		{
			list.Add(Direction.South);
		}
		if (num <= -100f || num >= 100f)
		{
			list.Add(Direction.West);
		}
	}

	public static Direction DirFromVector3(Vector3 vector, float buffer)
	{
		float num = Vector3.SignedAngle(vector, Vector3.right, Vector3.up);
		if (num >= 90f - buffer && num <= 90f + buffer)
		{
			return Direction.North;
		}
		if (num >= 0f - buffer && num <= 0f + buffer)
		{
			return Direction.East;
		}
		if (num >= -90f - buffer && num <= -90f + buffer)
		{
			return Direction.South;
		}
		if (num <= -180f + buffer || num >= 180f - buffer)
		{
			return Direction.West;
		}
		Debug.LogWarning("DirFromVector3 with angle " + num + " and buffer " + buffer + " returned null");
		return Direction.Null;
	}

	public static void ReverseList(List<Direction> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			list[i] = list[i].GetOpposite();
		}
	}

	public static int Bit(this Direction dir)
	{
		return dir switch
		{
			Direction.North => 0, 
			Direction.East => 1, 
			Direction.South => 2, 
			Direction.West => 3, 
			_ => 0, 
		};
	}
}
