using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Volumetric Audio/VA Mesh")]
public class VA_Mesh : VA_VolumetricShape
{
	[Tooltip("If you set this, then all shape settings will automatically be copied from the collider")]
	public MeshCollider MeshCollider;

	[Tooltip("If you set this, then all shape settings will automatically be copied from the collider")]
	public MeshFilter MeshFilter;

	[Tooltip("The mesh of the mesh shape (if you set MeshCollider or MeshFilter, this will be automatically overwritten)")]
	public Mesh Mesh;

	[Tooltip("The interval between each mesh update in seconds (-1 = no updates)")]
	public float MeshUpdateInterval = -1f;

	[Tooltip("How far apart each volume checking ray should be separated to avoid miscalculations. This value should be based on the size of your mesh, but be kept quite low")]
	public float RaySeparation = 0.1f;

	[SerializeField]
	private VA_MeshTree tree;

	[NonSerialized]
	private VA_MeshLinear linear;

	[NonSerialized]
	private float meshUpdateCooldown;

	public bool IsBaked
	{
		get
		{
			if (tree != null && tree.Nodes != null)
			{
				return tree.Nodes.Count > 0;
			}
			return false;
		}
	}

	public void ClearBake()
	{
		if (tree != null)
		{
			tree.Clear();
		}
	}

	public void Bake()
	{
		if (tree == null)
		{
			tree = new VA_MeshTree();
		}
		tree.Update(Mesh);
		if (linear != null)
		{
			linear.Clear();
		}
	}

	public override bool LocalPointInShape(Vector3 localPoint)
	{
		Vector3 worldPoint = base.transform.TransformPoint(localPoint);
		return PointInMesh(localPoint, worldPoint);
	}

	protected virtual void Reset()
	{
		IsHollow = true;
		MeshCollider = GetComponent<MeshCollider>();
		MeshFilter = GetComponent<MeshFilter>();
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (meshUpdateCooldown > MeshUpdateInterval)
		{
			meshUpdateCooldown = MeshUpdateInterval;
		}
		if (MeshUpdateInterval >= 0f)
		{
			meshUpdateCooldown -= Time.deltaTime;
			if (meshUpdateCooldown <= 0f)
			{
				meshUpdateCooldown = MeshUpdateInterval;
				if (IsBaked)
				{
					if (tree != null)
					{
						tree.Update(Mesh);
					}
				}
				else if (linear != null)
				{
					linear.Update(Mesh);
				}
			}
		}
		Vector3 position = default;
		if (!VA_Helper.GetListenerPosition(ref position))
		{
			return;
		}
		UpdateFields();
		Vector3 vector = position;
		Vector3 localPoint = base.transform.InverseTransformPoint(vector);
		if (Mesh != null)
		{
			if (IsHollow)
			{
				localPoint = SnapLocalPoint(localPoint);
				vector = base.transform.TransformPoint(localPoint);
				SetOuterPoint(vector);
			}
			else if (PointInMesh(localPoint, vector))
			{
				SetInnerPoint(vector, inside: true);
				localPoint = SnapLocalPoint(localPoint);
				vector = base.transform.TransformPoint(localPoint);
				SetOuterPoint(vector);
			}
			else
			{
				localPoint = SnapLocalPoint(localPoint);
				vector = base.transform.TransformPoint(localPoint);
				SetInnerOuterPoint(vector, inside: false);
			}
		}
	}

	private Vector3 FindClosestLocalPoint(Vector3 localPoint)
	{
		if (IsBaked)
		{
			return tree.FindClosestPoint(localPoint);
		}
		if (linear == null)
		{
			linear = new VA_MeshLinear();
		}
		if (!linear.HasTriangles)
		{
			linear.Update(Mesh);
		}
		return linear.FindClosestPoint(localPoint);
	}

	private void UpdateFields()
	{
		if (MeshCollider != null)
		{
			Mesh = MeshCollider.sharedMesh;
		}
		else if (MeshFilter != null)
		{
			Mesh = MeshFilter.sharedMesh;
		}
	}

	private int RaycastHitCount(Vector3 origin, Vector3 direction, float separation)
	{
		int num = 0;
		if (MeshCollider != null && separation > 0f)
		{
			float num2 = Vector3.Magnitude(MeshCollider.bounds.size);
			float num3 = num2;
			float num4 = num2;
			Ray ray = new Ray(origin, direction);
			Ray ray2 = new Ray(origin + direction * num2, -direction);
			RaycastHit hitInfo = default;
			for (int i = 0; i < 50; i++)
			{
				if (!MeshCollider.Raycast(ray, out hitInfo, num3))
				{
					break;
				}
				num3 -= hitInfo.distance + separation;
				ray.origin = hitInfo.point + ray.direction * separation;
				num++;
			}
			for (int j = 0; j < 50; j++)
			{
				if (!MeshCollider.Raycast(ray2, out hitInfo, num4))
				{
					break;
				}
				num4 -= hitInfo.distance + separation;
				ray2.origin = hitInfo.point + ray2.direction * separation;
				num++;
			}
		}
		return num;
	}

	private bool PointInMesh(Vector3 localPoint, Vector3 worldPoint)
	{
		if (!Mesh.bounds.Contains(localPoint))
		{
			return false;
		}
		int num = RaycastHitCount(worldPoint, Vector3.up, RaySeparation);
		if (num == 0 || num % 2 == 0)
		{
			return false;
		}
		return true;
	}

	private Vector3 SnapLocalPoint(Vector3 localPoint)
	{
		return FindClosestLocalPoint(localPoint);
	}
}
