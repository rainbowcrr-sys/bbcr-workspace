using UnityEngine;

public class BalloonSpawner : RoomFunction
{
	[SerializeField]
	private Balloon[] balloonPre = new Balloon[0];

	[SerializeField]
	private int min = 4;

	[SerializeField]
	private int max = 8;

	public override void Initialize(RoomController room)
	{
		int num = Random.Range(min, max);
		for (int i = 0; i < num; i++)
		{
			Object.Instantiate(balloonPre[Random.Range(0, balloonPre.Length)], base.transform).Initialize(room);
		}
	}
}
