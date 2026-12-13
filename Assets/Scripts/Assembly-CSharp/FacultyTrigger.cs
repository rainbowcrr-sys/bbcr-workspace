using System.Collections.Generic;
using UnityEngine;

public class FacultyTrigger : RoomFunction
{
	private List<PlayerManager> playerManagers = new List<PlayerManager>();

	private void Update()
	{
		foreach (PlayerManager playerManager in playerManagers)
		{
			playerManager.RuleBreak("Faculty", 1f);
		}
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
