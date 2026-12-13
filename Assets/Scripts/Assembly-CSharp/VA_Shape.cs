using UnityEngine;

public abstract class VA_Shape : MonoBehaviour
{
	public bool OuterPointSet;

	public Vector3 OuterPoint;

	public float OuterPointDistance;

	public virtual bool FinalPointSet => OuterPointSet;

	public virtual Vector3 FinalPoint => OuterPoint;

	public virtual float FinalPointDistance => OuterPointDistance;

	public void SetOuterPoint(Vector3 newOuterPoint)
	{
		Vector3 position = default;
		if (VA_Helper.GetListenerPosition(ref position))
		{
			OuterPointSet = true;
			OuterPoint = newOuterPoint;
			OuterPointDistance = Vector3.Distance(position, newOuterPoint);
		}
	}

	protected virtual void LateUpdate()
	{
		OuterPointSet = false;
	}
}
