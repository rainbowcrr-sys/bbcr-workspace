using UnityEngine;

public class FacultyBuilderBase : RoomBuilder
{
	private BoxCollider boxCollider;

	public override void Build()
	{
		base.Build();
		boxCollider = room.functionObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.size = lg.Ec.RealRoomSize(room) + Vector3.up * 10f;
		boxCollider.center = lg.Ec.RealRoomMid(room) + Vector3.up * 5f;
		room.functionObject.AddComponent<FacultyTrigger>();
	}
}
