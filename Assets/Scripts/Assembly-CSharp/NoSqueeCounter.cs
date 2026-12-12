using UnityEngine;

public class NoSqueeCounter : MonoBehaviour
{
	private StandardDoor door;

	[SerializeField]
	private int limit;

	private int count;

	public int Limit
	{
		set
		{
			limit = value;
		}
	}

	public StandardDoor Door
	{
		set
		{
			door = value;
		}
	}

	public void OnPlayerOpen()
	{
		count++;
		if (count >= limit)
		{
			door.makesNoise = true;
			Object.Destroy(this);
		}
	}

	private void OnDestroy()
	{
		door.OnPlayerOpen -= OnPlayerOpen;
	}
}
