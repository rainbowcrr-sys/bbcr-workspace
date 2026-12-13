using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Volumetric Audio/VA Capsule")]
public class VA_Capsule : VA_VolumetricShape
{
	[Tooltip("If you set this, then all shape settings will automatically be copied from the collider")]
	public CapsuleCollider CapsuleCollider;

	[Tooltip("The center of the capsule shape (if you set CapsuleCollider, this will be automatically overwritten)")]
	public Vector3 Center;

	[Tooltip("The radius of the capsule shape (if you set CapsuleCollider, this will be automatically overwritten)")]
	public float Radius = 1f;

	[Tooltip("The height of the capsule shape (if you set CapsuleCollider, this will be automatically overwritten)")]
	public float Height = 2f;

	[Tooltip("The direction of the capsule shape (if you set CapsuleCollider, this will be automatically overwritten)")]
	[VA_Popup(new string[] { "X-Axis", "Y-Axis", "Z-Axis" })]
	public int Direction = 1;

	private static Quaternion RotationX = Quaternion.Euler(0f, 0f, 90f);

	private static Quaternion RotationY = Quaternion.identity;

	private static Quaternion RotationZ = Quaternion.Euler(90f, 0f, 0f);

	private Matrix4x4 cachedMatrix = Matrix4x4.identity;

	public void RebuildMatrix()
	{
		Vector3 t = base.transform.TransformPoint(Center);
		Quaternion rotation = base.transform.rotation;
		Vector3 lossyScale = base.transform.lossyScale;
		switch (Direction)
		{
		case 0:
			rotation *= RotationX;
			break;
		case 1:
			rotation *= RotationY;
			break;
		case 2:
			rotation *= RotationZ;
			break;
		}
		lossyScale.x = (lossyScale.y = (lossyScale.z = Mathf.Max(lossyScale.x, lossyScale.z)));
		VA_Helper.MatrixTrs(t, rotation, lossyScale, ref cachedMatrix);
	}

	public override bool LocalPointInShape(Vector3 localPoint)
	{
		float halfHeight = Mathf.Max(0f, Height * 0.5f - Radius);
		return LocalPointInCapsule(localPoint, halfHeight);
	}

	protected virtual void Awake()
	{
		CapsuleCollider = GetComponent<CapsuleCollider>();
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
			Vector3 lossyScale = base.transform.lossyScale;
			float num = VA_Helper.Divide(lossyScale.y, Mathf.Max(lossyScale.x, lossyScale.z));
			float halfHeight = Mathf.Max(0f, Height * num * 0.5f - Radius);
			if (IsHollow)
			{
				localPoint = SnapLocalPoint(localPoint, halfHeight);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetOuterPoint(vector);
			}
			else if (LocalPointInCapsule(localPoint, halfHeight))
			{
				SetInnerPoint(vector, inside: true);
				localPoint = SnapLocalPoint(localPoint, halfHeight);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetOuterPoint(vector);
			}
			else
			{
				localPoint = SnapLocalPoint(localPoint, halfHeight);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetInnerOuterPoint(vector, inside: false);
			}
		}
	}

	private void UpdateFields()
	{
		if (CapsuleCollider != null)
		{
			Center = CapsuleCollider.center;
			Radius = CapsuleCollider.radius;
			Height = CapsuleCollider.height;
			Direction = CapsuleCollider.direction;
		}
	}

	private bool LocalPointInCapsule(Vector3 localPoint, float halfHeight)
	{
		if (localPoint.y > halfHeight)
		{
			localPoint.y -= halfHeight;
			return localPoint.sqrMagnitude < Radius * Radius;
		}
		if (localPoint.y < 0f - halfHeight)
		{
			localPoint.y += halfHeight;
			return localPoint.sqrMagnitude < Radius * Radius;
		}
		localPoint.y = 0f;
		return localPoint.sqrMagnitude < Radius * Radius;
	}

	private Vector3 SnapLocalPoint(Vector3 localPoint, float halfHeight)
	{
		if (localPoint.y > halfHeight)
		{
			localPoint.y -= halfHeight;
			localPoint = localPoint.normalized * Radius;
			localPoint.y += halfHeight;
		}
		else if (localPoint.y < 0f - halfHeight)
		{
			localPoint.y += halfHeight;
			localPoint = localPoint.normalized * Radius;
			localPoint.y -= halfHeight;
		}
		else
		{
			float y = localPoint.y;
			localPoint.y = 0f;
			localPoint = localPoint.normalized * Radius;
			localPoint.y = y;
		}
		return localPoint;
	}
}
