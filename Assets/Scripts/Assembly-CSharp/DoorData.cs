using System;

[Serializable]
public class DoorData
{
	public int roomId;

	public Door doorPre;

	public IntVector2 position;

	public Direction dir;

	public DoorData(int roomId, Door doorPre, IntVector2 position, Direction dir)
	{
		this.roomId = roomId;
		this.doorPre = doorPre;
		this.position = position;
		this.dir = dir;
	}
}
