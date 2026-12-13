using UnityEngine;

public class StandardDoorLockOverride : MonoBehaviour, IClickable<int>
{
	[SerializeField]
	private StandardDoor door;

	public void Clicked(int player)
	{
		bool locked = door.locked;
		door.locked = false;
		door.Clicked(player);
		door.locked = locked;
	}
}
