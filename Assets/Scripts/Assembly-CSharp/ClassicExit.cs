using UnityEngine;

public class ClassicExit : Elevator
{
	[SerializeField]
	private GameObject wall;

	[SerializeField]
	private GameObject wallWithMap;

	private bool openedOnce;

	public override void Close()
	{
		open = false;
		gateCollider.enabled = true;
		if (openedOnce)
		{
			audMan.PlaySingle(audGateClose);
			wallWithMap.SetActive(value: true);
		}
		else
		{
			wall.SetActive(value: true);
		}
		openedOnce = true;
	}

	public override void Open()
	{
		open = true;
		gateCollider.enabled = false;
		wall.SetActive(value: false);
		wallWithMap.SetActive(value: false);
	}
}
