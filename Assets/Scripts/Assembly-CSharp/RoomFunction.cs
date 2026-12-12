using UnityEngine;

public class RoomFunction : MonoBehaviour
{
	private RoomController room;

	[SerializeField]
	private BoxCollider boxCollider;

	public virtual void Initialize(RoomController room)
	{
		this.room = room;
		if (boxCollider != null)
		{
			boxCollider.isTrigger = true;
			boxCollider.size = room.ec.RealRoomSize(room) + Vector3.up * 10f;
			boxCollider.center = room.ec.RealRoomMid(room) + Vector3.up * 5f;
		}
	}
}
