using UnityEngine;

public class PlayerDetour
{
	public delegate Vector3 CalculatePosition(Vector3 currentPosition, out bool success);

	public CalculatePosition GetPosition;

	public int priority;

	public PlayerDetour(int priority)
	{
		this.priority = priority;
	}
}
