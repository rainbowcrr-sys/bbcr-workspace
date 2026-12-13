using System;
using UnityEngine;

[Serializable]
public struct IntVector2
{
	public int x;

	public int z;

	public IntVector2(int x, int z)
	{
		this.x = x;
		this.z = z;
	}

	public static IntVector2 operator +(IntVector2 a, IntVector2 b)
	{
		a.x += b.x;
		a.z += b.z;
		return a;
	}

	public static IntVector2 operator -(IntVector2 a, IntVector2 b)
	{
		a.x -= b.x;
		a.z -= b.z;
		return a;
	}

	public static IntVector2 operator *(IntVector2 a, int b)
	{
		a.x *= b;
		a.z *= b;
		return a;
	}

	public static bool operator ==(IntVector2 a, IntVector2 b)
	{
		if (a.x == b.x)
		{
			return a.z == b.z;
		}
		return false;
	}

	public static bool operator !=(IntVector2 a, IntVector2 b)
	{
		if (a.x == b.x)
		{
			return a.z != b.z;
		}
		return true;
	}

	public static IntVector2 ControlledRandomPosition(int minX, int maxX, int minZ, int maxZ, System.Random rng)
	{
		return new IntVector2(rng.Next(minX, maxX), rng.Next(minZ, maxZ));
	}

	public static IntVector2 RandomPosition(int rangeX, int rangeZ)
	{
		return new IntVector2(UnityEngine.Random.Range(0, rangeX), UnityEngine.Random.Range(0, rangeZ));
	}

	public static Vector2 ToVector2(IntVector2 iv2)
	{
		return new Vector2(iv2.x, iv2.z);
	}

	public static IntVector2 GetGridPosition(Vector3 position)
	{
		return new IntVector2
		{
			x = Mathf.FloorToInt(position.x / 10f),
			z = Mathf.FloorToInt(position.z / 10f)
		};
	}

	public static IntVector2 CombineLowest(IntVector2 vectorA, IntVector2 vectorB)
	{
		IntVector2 result = default;
		if (vectorA.x > vectorB.x)
		{
			result.x = vectorB.x;
		}
		else
		{
			result.x = vectorA.x;
		}
		if (vectorA.z > vectorB.z)
		{
			result.z = vectorB.z;
		}
		else
		{
			result.z = vectorA.z;
		}
		return result;
	}

	public static IntVector2 CombineGreatest(IntVector2 vectorA, IntVector2 vectorB)
	{
		IntVector2 result = default;
		if (vectorA.x > vectorB.x)
		{
			result.x = vectorA.x;
		}
		else
		{
			result.x = vectorB.x;
		}
		if (vectorA.z > vectorB.z)
		{
			result.z = vectorA.z;
		}
		else
		{
			result.z = vectorB.z;
		}
		return result;
	}
}
