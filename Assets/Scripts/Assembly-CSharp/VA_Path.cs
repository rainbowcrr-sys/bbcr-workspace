using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Volumetric Audio/VA Path")]
public class VA_Path : VA_Shape
{
	[Tooltip("The local space points for the path")]
	public List<Vector3> Points = new List<Vector3>();

	protected override void LateUpdate()
	{
		base.LateUpdate();
		Vector3 position = default;
		if (!VA_Helper.GetListenerPosition(ref position) || Points.Count <= 1)
		{
			return;
		}
		Vector3 position2 = position;
		Vector3 vector = base.transform.InverseTransformPoint(position2);
		float num = float.PositiveInfinity;
		Vector3 position3 = Vector3.zero;
		for (int i = 1; i < Points.Count; i++)
		{
			Vector3 vector2 = VA_Helper.ClosestPointToLineSegment(Points[i - 1], Points[i], vector);
			float sqrMagnitude = (vector2 - vector).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				position3 = vector2;
			}
		}
		position2 = base.transform.TransformPoint(position3);
		SetOuterPoint(position2);
	}
}
