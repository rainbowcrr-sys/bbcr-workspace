using UnityEngine;

public abstract class VA_VolumetricShape : VA_Shape
{
	[Tooltip("If you set this, then sound will only emit from the thin shell around the shape, else it will emit from inside too")]
	public bool IsHollow;

	public bool InnerPointSet;

	public Vector3 InnerPoint;

	public float InnerPointDistance;

	public bool InnerPointInside;

	public override bool FinalPointSet
	{
		get
		{
			if (!IsHollow)
			{
				return InnerPointSet;
			}
			return OuterPointSet;
		}
	}

	public override Vector3 FinalPoint
	{
		get
		{
			if (!IsHollow)
			{
				return InnerPoint;
			}
			return OuterPoint;
		}
	}

	public override float FinalPointDistance
	{
		get
		{
			if (!IsHollow)
			{
				return InnerPointDistance;
			}
			return OuterPointDistance;
		}
	}

	public bool PointInShape(Vector3 worldPoint)
	{
		Vector3 localPoint = base.transform.InverseTransformPoint(worldPoint);
		return LocalPointInShape(localPoint);
	}

	public abstract bool LocalPointInShape(Vector3 localPoint);

	public void SetInnerPoint(Vector3 newInnerPoint, bool inside)
	{
		Vector3 position = default;
		if (VA_Helper.GetListenerPosition(ref position))
		{
			InnerPointSet = true;
			InnerPoint = newInnerPoint;
			InnerPointDistance = Vector3.Distance(position, newInnerPoint);
			InnerPointInside = inside;
		}
	}

	public void SetInnerOuterPoint(Vector3 newInnerOuterPoint, bool inside)
	{
		SetInnerPoint(newInnerOuterPoint, inside);
		SetOuterPoint(newInnerOuterPoint);
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		InnerPointSet = false;
	}
}
