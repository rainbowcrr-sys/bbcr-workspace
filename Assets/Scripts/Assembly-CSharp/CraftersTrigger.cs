using UnityEngine;

public class CraftersTrigger : MonoBehaviour
{
	public ArtsAndCrafters crafters;

	public IntVector2 target;

	public float spawnChance;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && crafters != null && Random.value <= spawnChance)
		{
			crafters.SpawnAt(target);
		}
	}
}
