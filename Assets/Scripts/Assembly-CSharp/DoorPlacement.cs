public class DoorPlacement
{
	public RoomController room;

	public Door doorPre;

	public IntVector2 position;

	public Direction dir;

	public DoorPlacement(RoomController room, Door doorPre, IntVector2 position, Direction dir)
	{
		this.room = room;
		this.doorPre = doorPre;
		this.position = position;
		this.dir = dir;
	}
}
