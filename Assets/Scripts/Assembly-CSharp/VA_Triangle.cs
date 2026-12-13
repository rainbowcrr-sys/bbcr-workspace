using System;
using UnityEngine;

[Serializable]
public class VA_Triangle
{
	public Vector3 A;

	public Vector3 B;

	public Vector3 C;

	public VA_Plane PlaneABC;

	public VA_Plane PlaneAB;

	public VA_Plane PlaneBC;

	public VA_Plane PlaneCA;

	public Vector3 Min => Vector3.Min(A, Vector3.Min(B, C));

	public Vector3 Max => Vector3.Max(A, Vector3.Max(B, C));

	public float MidX => (A.x + B.x + C.x) / 3f;

	public float MidY => (A.y + B.y + C.y) / 3f;

	public float MidZ => (A.z + B.z + C.z) / 3f;

	public void CalculatePlanes()
	{
		PlaneABC = new VA_Plane(A, B, C);
		PlaneAB = new VA_Plane(A, B, A + PlaneABC.Normal);
		PlaneBC = new VA_Plane(B, C, B + PlaneABC.Normal);
		PlaneCA = new VA_Plane(C, A, C + PlaneABC.Normal);
	}

	public Vector3 ClosestTo(Vector3 p)
	{
		if (PlaneAB.SideOf(p))
		{
			return ClosestPointToLineSegment(A, B, p);
		}
		if (PlaneBC.SideOf(p))
		{
			return ClosestPointToLineSegment(B, C, p);
		}
		if (PlaneCA.SideOf(p))
		{
			return ClosestPointToLineSegment(C, A, p);
		}
		return PlaneABC.ClosestTo(p);
	}

	private Vector3 ClosestPointToLineSegment(Vector3 a, Vector3 b, Vector3 p)
	{
		float num = b.x - a.x;
		float num2 = b.y - a.y;
		float num3 = b.z - a.z;
		float num4 = num * num + num2 * num2 + num3 * num3;
		if (num4 > 0f)
		{
			float num5 = p.x - a.x;
			float num6 = p.y - a.y;
			float num7 = p.z - a.z;
			float num8 = num5 * num + num6 * num2 + num7 * num3 / num4;
			if ((double)num8 <= 0.0)
			{
				num8 = 0f;
			}
			else if (num8 > 1f)
			{
				num8 = 1f;
			}
			a.x += num * num8;
			a.y += num2 * num8;
			a.z += num3 * num8;
			return a;
		}
		return a;
	}
}
