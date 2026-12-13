using System.Collections.Generic;
using UnityEngine;

public class VA_MeshLinear
{
	private List<VA_Triangle> triangles;

	public bool HasTriangles
	{
		get
		{
			if (triangles != null)
			{
				return triangles.Count > 0;
			}
			return false;
		}
	}

	public void Clear()
	{
		if (triangles != null)
		{
			triangles.Clear();
		}
	}

	public void Update(Mesh mesh)
	{
		int num = 0;
		if (triangles == null)
		{
			triangles = new List<VA_Triangle>();
		}
		if (mesh != null)
		{
			Vector3[] vertices = mesh.vertices;
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				if (mesh.GetTopology(i) == MeshTopology.Triangles)
				{
					int[] array = mesh.GetTriangles(i);
					for (int j = 0; j < array.Length; j += 3)
					{
						VA_Triangle triangle = GetTriangle(num++);
						triangle.A = vertices[array[j]];
						triangle.B = vertices[array[j + 1]];
						triangle.C = vertices[array[j + 2]];
						triangle.CalculatePlanes();
					}
				}
			}
		}
		triangles.RemoveRange(num, triangles.Count - num);
	}

	public Vector3 FindClosestPoint(Vector3 point)
	{
		Vector3 result = point;
		if (triangles != null)
		{
			float num = float.PositiveInfinity;
			for (int num2 = triangles.Count - 1; num2 >= 0; num2--)
			{
				Vector3 vector = triangles[num2].ClosestTo(point);
				float num3 = vector.x - point.x;
				float num4 = vector.y - point.y;
				float num5 = vector.z - point.z;
				float num6 = num3 * num3 + num4 * num4 + num5 * num5;
				if (num6 < num)
				{
					num = num6;
					result = vector;
				}
			}
		}
		return result;
	}

	private VA_Triangle GetTriangle(int triangleCount)
	{
		if (triangleCount == triangles.Count)
		{
			VA_Triangle vA_Triangle = new VA_Triangle();
			triangles.Add(vA_Triangle);
			return vA_Triangle;
		}
		return triangles[triangleCount];
	}
}
