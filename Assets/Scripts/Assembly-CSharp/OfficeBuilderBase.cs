using UnityEngine;

public class OfficeBuilderBase : RoomBuilder
{
	[SerializeField]
	protected TapePlayer tapePlayerPref;

	protected TapePlayer tapePlayer;

	private BoxCollider boxCollider;

	public override void Build()
	{
		base.Build();
		lg.Ec.BuildBuffer(room, Vector3.one * 10f);
		tapePlayer = Object.Instantiate(tapePlayerPref, room.transform);
		boxCollider = room.functionObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.size = lg.Ec.RealRoomSize(room) + Vector3.up * 10f;
		boxCollider.center = lg.Ec.RealRoomMid(room) + Vector3.up * 5f;
		room.functionObject.AddComponent<RuleFreeZone>();
	}
}
