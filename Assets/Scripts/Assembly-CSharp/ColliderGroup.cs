using UnityEngine;

public class ColliderGroup : MonoBehaviour
{
	private int playerCount;

	private int npcCount;

	private bool hasPlayer;

	private bool hasNPC;

	public bool HasPlayer => hasPlayer;

	public bool HasNPC => hasNPC;

	public void Enable(bool enable)
	{
		if (enable)
		{
			base.gameObject.SetActive(value: true);
			return;
		}
		base.gameObject.SetActive(value: false);
		ResetValues();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			playerCount++;
		}
		else if (other.tag == "NPC" && other.isTrigger)
		{
			npcCount++;
		}
		UpdateBools();
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			playerCount--;
		}
		else if (other.tag == "NPC" && other.isTrigger)
		{
			npcCount--;
		}
		UpdateBools();
	}

	private void UpdateBools()
	{
		if (playerCount > 0)
		{
			hasPlayer = true;
		}
		else
		{
			hasPlayer = false;
		}
		if (npcCount > 0)
		{
			hasNPC = true;
		}
		else
		{
			hasNPC = false;
		}
	}

	public void ResetValues()
	{
		playerCount = 0;
		npcCount = 0;
		UpdateBools();
	}
}
