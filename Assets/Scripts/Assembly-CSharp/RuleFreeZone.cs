using System.Collections.Generic;
using UnityEngine;

public class RuleFreeZone : RoomFunction
{
	protected List<PlayerManager> playerManagers = new List<PlayerManager>();

	private void Update()
	{
		foreach (PlayerManager playerManager in playerManagers)
		{
			playerManager.ClearGuilt();
		}
		VirtualUpdate();
	}

	public virtual void VirtualUpdate()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			playerManagers.Add(other.GetComponent<PlayerManager>());
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			playerManagers.Remove(other.GetComponent<PlayerManager>());
		}
	}
}
