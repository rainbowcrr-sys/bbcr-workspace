using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Volumetric Audio/VA Sphere")]
public class VA_Sphere : VA_VolumetricShape
{
	[Tooltip("If you set this, then all shape settings will automatically be copied from the collider")]
	public SphereCollider SphereCollider;

	[Tooltip("The center of the sphere shape (if you set SphereCollider, this will be automatically overwritten)")]
	public Vector3 Center;

	[Tooltip("The radius of the sphere shape (if you set SphereCollider, this will be automatically overwritten)")]
	public float Radius = 1f;

	private Matrix4x4 cachedMatrix = Matrix4x4.identity;

	public void RebuildMatrix()
	{
		Vector3 t = base.transform.TransformPoint(Center);
		Quaternion rotation = base.transform.rotation;
		Vector3 lossyScale = base.transform.lossyScale;
		lossyScale.x = (lossyScale.y = (lossyScale.z = Mathf.Max(Mathf.Max(lossyScale.x, lossyScale.y), lossyScale.z)));
		VA_Helper.MatrixTrs(t, rotation, lossyScale, ref cachedMatrix);
	}

	public override bool LocalPointInShape(Vector3 localPoint)
	{
		return LocalPointInSphere(localPoint);
	}

	protected virtual void Awake()
	{
		SphereCollider = GetComponent<SphereCollider>();
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		Vector3 position = default;
		if (VA_Helper.GetListenerPosition(ref position))
		{
			UpdateFields();
			RebuildMatrix();
			Vector3 vector = position;
			Vector3 localPoint = cachedMatrix.inverse.MultiplyPoint(vector);
			if (IsHollow)
			{
				localPoint = SnapLocalPoint(localPoint);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetOuterPoint(vector);
			}
			else if (LocalPointInSphere(localPoint))
			{
				SetInnerPoint(vector, inside: true);
				localPoint = SnapLocalPoint(localPoint);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetOuterPoint(vector);
			}
			else
			{
				localPoint = SnapLocalPoint(localPoint);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetInnerOuterPoint(vector, inside: false);
			}
		}
	}

	private void UpdateFields()
	{
		if (SphereCollider != null)
		{
			Center = SphereCollider.center;
			Radius = SphereCollider.radius;
		}
	}

	private bool LocalPointInSphere(Vector3 localPoint)
	{
		return localPoint.sqrMagnitude < Radius * Radius;
	}

	private Vector3 SnapLocalPoint(Vector3 localPoint)
	{
		return localPoint.normalized * Radius;
	}
}
