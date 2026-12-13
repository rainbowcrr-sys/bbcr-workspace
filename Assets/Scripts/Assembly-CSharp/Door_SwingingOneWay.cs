using UnityEngine;

public class Door_SwingingOneWay : SwingDoor
{
	[SerializeField]
	private Collider oneWayCollider;

	protected override void Start()
	{
		base.Start();
		base.bTile.Block(direction.GetOpposite(), block: true);
	}

	public override void OpenTimed(float time, bool makeNoise)
	{
		if (!locked)
		{
			oneWayCollider.enabled = false;
		}
		base.OpenTimed(time, makeNoise);
	}

	public override void Shut()
	{
		oneWayCollider.enabled = true;
		base.Shut();
	}
}
