using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Volumetric Audio/VA Box")]
public class VA_Box : VA_VolumetricShape
{
	[Tooltip("If you set this, then all shape settings will automatically be copied from the collider")]
	public BoxCollider BoxCollider;

	[Tooltip("The center of the box shape (if you set BoxCollider, this will be automatically overwritten)")]
	public Vector3 Center;

	[Tooltip("The size of the box shape (if you set BoxCollider, this will be automatically overwritten)")]
	public Vector3 Size = Vector3.one;

	private Matrix4x4 cachedMatrix = Matrix4x4.identity;

	public void RebuildMatrix()
	{
		Vector3 t = base.transform.TransformPoint(Center);
		Quaternion rotation = base.transform.rotation;
		Vector3 lossyScale = base.transform.lossyScale;
		lossyScale.x *= Size.x;
		lossyScale.y *= Size.y;
		lossyScale.z *= Size.z;
		VA_Helper.MatrixTrs(t, rotation, lossyScale, ref cachedMatrix);
	}

	public override bool LocalPointInShape(Vector3 localPoint)
	{
		return LocalPointInBox(localPoint);
	}

	protected virtual void Reset()
	{
		BoxCollider = GetComponent<BoxCollider>();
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
			else if (LocalPointInBox(localPoint))
			{
				SetInnerPoint(vector, inside: true);
				localPoint = SnapLocalPoint(localPoint);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetOuterPoint(vector);
			}
			else
			{
				localPoint = ClipLocalPoint(localPoint);
				vector = cachedMatrix.MultiplyPoint(localPoint);
				SetInnerOuterPoint(vector, inside: false);
			}
		}
	}

	private void UpdateFields()
	{
		if (BoxCollider != null)
		{
			Center = BoxCollider.center;
			Size = BoxCollider.size;
		}
	}

	private bool LocalPointInBox(Vector3 localPoint)
	{
		if (localPoint.x < -0.5f)
		{
			return false;
		}
		if (localPoint.x > 0.5f)
		{
			return false;
		}
		if (localPoint.y < -0.5f)
		{
			return false;
		}
		if (localPoint.y > 0.5f)
		{
			return false;
		}
		if (localPoint.z < -0.5f)
		{
			return false;
		}
		if (localPoint.z > 0.5f)
		{
			return false;
		}
		return true;
	}

	private Vector3 SnapLocalPoint(Vector3 localPoint)
	{
		float num = Mathf.Abs(localPoint.x);
		float num2 = Mathf.Abs(localPoint.y);
		float num3 = Mathf.Abs(localPoint.z);
		if (num > num2 && num > num3)
		{
			localPoint *= VA_Helper.Reciprocal(num * 2f);
		}
		else if (num2 > num && num2 > num3)
		{
			localPoint *= VA_Helper.Reciprocal(num2 * 2f);
		}
		else
		{
			localPoint *= VA_Helper.Reciprocal(num3 * 2f);
		}
		return localPoint;
	}

	private Vector3 ClipLocalPoint(Vector3 localPoint)
	{
		if (localPoint.x < -0.5f)
		{
			localPoint.x = -0.5f;
		}
		if (localPoint.x > 0.5f)
		{
			localPoint.x = 0.5f;
		}
		if (localPoint.y < -0.5f)
		{
			localPoint.y = -0.5f;
		}
		if (localPoint.y > 0.5f)
		{
			localPoint.y = 0.5f;
		}
		if (localPoint.z < -0.5f)
		{
			localPoint.z = -0.5f;
		}
		if (localPoint.z > 0.5f)
		{
			localPoint.z = 0.5f;
		}
		return localPoint;
	}
}
