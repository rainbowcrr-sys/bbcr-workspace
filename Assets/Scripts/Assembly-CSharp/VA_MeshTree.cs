using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class VA_MeshTree
{
	[Serializable]
	public class Node
	{
		public Bounds Bound;

		public int PositiveIndex;

		public int NegativeIndex;

		public int TriangleIndex;

		public int TriangleCount;
	}

	public List<Node> Nodes = new List<Node>();

	public List<VA_Triangle> Triangles = new List<VA_Triangle>();

	private static List<VA_Triangle> searchResults = new List<VA_Triangle>();

	private static float searchRange;

	private static float searchMaximum;

	private static Vector3 searchPoint;

	public void Clear()
	{
		Nodes.Clear();
		Triangles.Clear();
	}

	public void Update(Mesh mesh)
	{
		Clear();
		if (mesh != null)
		{
			Node node = new Node();
			Nodes.Add(node);
			List<VA_Triangle> allTriangles = GetAllTriangles(mesh);
			Pack(node, allTriangles);
		}
	}

	public Vector3 FindClosestPoint(Vector3 point)
	{
		if (Nodes.Count > 0)
		{
			searchResults.Clear();
			searchRange = float.PositiveInfinity;
			searchPoint = point;
			Search(Nodes[0]);
			float num = float.PositiveInfinity;
			Vector3 result = point;
			for (int num2 = searchResults.Count - 1; num2 >= 0; num2--)
			{
				Vector3 vector = searchResults[num2].ClosestTo(point);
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
			return result;
		}
		return point;
	}

	private void Search(Node node)
	{
		if (node.TriangleCount > 0)
		{
			AddToResults(node);
			return;
		}
		Bounds bound = node.Bound;
		if (!(bound.SqrDistance(searchPoint) - 0.001f > searchRange))
		{
			float num = MaximumDistance(bound.min, bound.max);
			if (num + 0.001f < searchRange)
			{
				searchRange = num + 0.01f;
			}
			if (node.PositiveIndex != 0)
			{
				Search(Nodes[node.PositiveIndex]);
			}
			if (node.NegativeIndex != 0)
			{
				Search(Nodes[node.NegativeIndex]);
			}
		}
	}

	private float MaximumDistance(Vector3 min, Vector3 max)
	{
		searchMaximum = 0f;
		FarSqrDistance(min.x, min.y, min.z);
		FarSqrDistance(max.x, min.y, min.z);
		FarSqrDistance(min.x, min.y, max.z);
		FarSqrDistance(max.x, min.y, max.z);
		FarSqrDistance(min.x, max.y, min.z);
		FarSqrDistance(max.x, max.y, min.z);
		FarSqrDistance(min.x, max.y, max.z);
		FarSqrDistance(max.x, max.y, max.z);
		return searchMaximum;
	}

	private static void FarSqrDistance(float x, float y, float z)
	{
		x -= searchPoint.x;
		y -= searchPoint.y;
		z -= searchPoint.z;
		float num = x * x + y * y + z * z;
		if (num > searchMaximum)
		{
			searchMaximum = num;
		}
	}

	private void AddToResults(Node node)
	{
		for (int i = node.TriangleIndex; i < node.TriangleIndex + node.TriangleCount; i++)
		{
			searchResults.Add(Triangles[i]);
		}
	}

	private List<VA_Triangle> GetAllTriangles(Mesh mesh)
	{
		List<VA_Triangle> list = new List<VA_Triangle>();
		Vector3[] vertices = mesh.vertices;
		for (int i = 0; i < mesh.subMeshCount; i++)
		{
			if (mesh.GetTopology(i) == MeshTopology.Triangles)
			{
				int[] triangles = mesh.GetTriangles(i);
				for (int j = 0; j < triangles.Length; j += 3)
				{
					VA_Triangle vA_Triangle = new VA_Triangle();
					list.Add(vA_Triangle);
					vA_Triangle.A = vertices[triangles[j]];
					vA_Triangle.B = vertices[triangles[j + 1]];
					vA_Triangle.C = vertices[triangles[j + 2]];
					vA_Triangle.CalculatePlanes();
				}
			}
		}
		return list;
	}

	private void Pack(Node node, List<VA_Triangle> tris)
	{
		CalculateBound(node, tris);
		if (tris.Count < 5)
		{
			node.TriangleIndex = Triangles.Count;
			node.TriangleCount = tris.Count;
			Triangles.AddRange(tris);
			return;
		}
		List<VA_Triangle> list = new List<VA_Triangle>();
		List<VA_Triangle> list2 = new List<VA_Triangle>();
		int axis = 0;
		float pivot = 0f;
		CalculateAxisAndPivot(tris, ref axis, ref pivot);
		switch (axis)
		{
		case 0:
			foreach (VA_Triangle tri in tris)
			{
				if (tri.MidX >= pivot)
				{
					list.Add(tri);
				}
				else
				{
					list2.Add(tri);
				}
			}
			break;
		case 1:
			foreach (VA_Triangle tri2 in tris)
			{
				if (tri2.MidY >= pivot)
				{
					list.Add(tri2);
				}
				else
				{
					list2.Add(tri2);
				}
			}
			break;
		case 2:
			foreach (VA_Triangle tri3 in tris)
			{
				if (tri3.MidZ >= pivot)
				{
					list.Add(tri3);
				}
				else
				{
					list2.Add(tri3);
				}
			}
			break;
		}
		if (list.Count == 0 || list2.Count == 0)
		{
			list.Clear();
			list2.Clear();
			int num = tris.Count / 2;
			for (int i = 0; i < num; i++)
			{
				list.Add(tris[i]);
			}
			for (int j = num; j < tris.Count; j++)
			{
				list2.Add(tris[j]);
			}
		}
		node.PositiveIndex = Nodes.Count;
		Node node2 = new Node();
		Nodes.Add(node2);
		Pack(node2, list);
		node.NegativeIndex = Nodes.Count;
		Node node3 = new Node();
		Nodes.Add(node3);
		Pack(node3, list2);
	}

	private void CalculateBound(Node node, List<VA_Triangle> tris)
	{
		if (tris.Count <= 0)
		{
			return;
		}
		Vector3 vector = tris[0].Min;
		Vector3 vector2 = tris[0].Max;
		foreach (VA_Triangle tri in tris)
		{
			vector = Vector3.Min(vector, tri.Min);
			vector2 = Vector3.Max(vector2, tri.Max);
		}
		node.Bound.SetMinMax(vector, vector2);
	}

	private void CalculateAxisAndPivot(List<VA_Triangle> tris, ref int axis, ref float pivot)
	{
		Vector3 vector = tris[0].Min;
		Vector3 vector2 = tris[0].Max;
		Vector3 zero = Vector3.zero;
		foreach (VA_Triangle tri in tris)
		{
			vector = Vector3.Min(vector, tri.Min);
			vector2 = Vector3.Max(vector2, tri.Max);
			zero += tri.A + tri.B + tri.C;
		}
		Vector3 vector3 = vector2 - vector;
		if (vector3.x > vector3.y && vector3.x > vector3.z)
		{
			axis = 0;
			pivot = VA_Helper.Divide(zero.x, (float)tris.Count * 3f);
		}
		else if (vector3.y > vector3.x && vector3.y > vector3.z)
		{
			axis = 1;
			pivot = VA_Helper.Divide(zero.y, (float)tris.Count * 3f);
		}
		else
		{
			axis = 2;
			pivot = VA_Helper.Divide(zero.z, (float)tris.Count * 3f);
		}
	}
}
